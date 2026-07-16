using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;
using ClientAbcPharmacy.Application.Services;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.UnitTests.Fakes;
using Xunit;

namespace ClientAbcPharmacy.UnitTests
{
    public class SaleServiceTests
    {
        [Fact]
        public async Task RecordSaleAsync_ShouldDeductQuantityAndAddSaleRecord()
        {
            // Arrange
            var medRepo = new FakeMedicineRepository();
            var saleRepo = new FakeSaleRepository();
            
            var medId = Guid.NewGuid();
            var medicine = new Medicine
            {
                Id = medId,
                FullName = "Paracetamol 500mg",
                Brand = "Panadol",
                ExpiryDate = DateTime.Today.AddDays(100),
                Quantity = 100,
                Price = 2.50m
            };
            await medRepo.AddAsync(medicine);

            var service = new SaleService(saleRepo, medRepo);
            var saleDto = new CreateSaleDto
            {
                MedicineId = medId,
                QuantitySold = 10
            };

            // Act
            var result = await service.RecordSaleAsync(saleDto);

            // Assert
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("Paracetamol 500mg", result.MedicineName);
            Assert.Equal(10, result.QuantitySold);
            Assert.Equal(2.50m, result.PricePerUnit);
            Assert.Equal(25.00m, result.TotalPrice);
            
            // Verify stock was decremented
            var updatedMedicine = await medRepo.GetByIdAsync(medId);
            Assert.NotNull(updatedMedicine);
            Assert.Equal(90, updatedMedicine.Quantity);
            
            // Verify transaction was logged
            Assert.Single(saleRepo.Sales);
            Assert.Equal(result.Id, saleRepo.Sales[0].Id);
        }

        [Fact]
        public async Task RecordSaleAsync_ShouldThrowException_WhenMedicineNotFound()
        {
            // Arrange
            var medRepo = new FakeMedicineRepository();
            var saleRepo = new FakeSaleRepository();
            var service = new SaleService(saleRepo, medRepo);

            var saleDto = new CreateSaleDto
            {
                MedicineId = Guid.NewGuid(),
                QuantitySold = 5
            };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.RecordSaleAsync(saleDto));
        }

        [Fact]
        public async Task RecordSaleAsync_ShouldThrowException_WhenStockIsInsufficient()
        {
            // Arrange
            var medRepo = new FakeMedicineRepository();
            var saleRepo = new FakeSaleRepository();
            
            var medId = Guid.NewGuid();
            var medicine = new Medicine
            {
                Id = medId,
                FullName = "Paracetamol 500mg",
                Brand = "Panadol",
                ExpiryDate = DateTime.Today.AddDays(100),
                Quantity = 4, // Only 4 left!
                Price = 2.50m
            };
            await medRepo.AddAsync(medicine);

            var service = new SaleService(saleRepo, medRepo);
            var saleDto = new CreateSaleDto
            {
                MedicineId = medId,
                QuantitySold = 5 // Requesting 5
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RecordSaleAsync(saleDto));
            Assert.Contains("Insufficient stock", exception.Message);
        }

        [Fact]
        public async Task RecordSaleAsync_ShouldThrowException_WhenMedicineIsExpired()
        {
            // Arrange
            var medRepo = new FakeMedicineRepository();
            var saleRepo = new FakeSaleRepository();
            
            var medId = Guid.NewGuid();
            var medicine = new Medicine
            {
                Id = medId,
                FullName = "Expired Aspirin",
                Brand = "Bayer",
                ExpiryDate = DateTime.Today.AddDays(-1), // Expired yesterday!
                Quantity = 50,
                Price = 5.00m
            };
            await medRepo.AddAsync(medicine);

            var service = new SaleService(saleRepo, medRepo);
            var saleDto = new CreateSaleDto
            {
                MedicineId = medId,
                QuantitySold = 5
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RecordSaleAsync(saleDto));
            Assert.Contains("Cannot sell expired medicine", exception.Message);
        }
    }
}
