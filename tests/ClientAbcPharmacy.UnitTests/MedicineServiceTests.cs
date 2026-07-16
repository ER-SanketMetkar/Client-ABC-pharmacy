using System;
using System.Linq;
using System.Threading.Tasks;
using ClientAbcPharmacy.Application.DTOs;
using ClientAbcPharmacy.Application.Services;
using ClientAbcPharmacy.Domain.Entities;
using ClientAbcPharmacy.UnitTests.Fakes;
using Xunit;

namespace ClientAbcPharmacy.UnitTests
{
    public class MedicineServiceTests
    {
        [Fact]
        public async Task AddMedicineAsync_ShouldAddMedicineSuccessfully()
        {
            // Arrange
            var repo = new FakeMedicineRepository();
            var service = new MedicineService(repo);
            var dto = new CreateMedicineDto
            {
                FullName = "Ibuprofen 400mg",
                Brand = "Nurofen",
                ExpiryDate = DateTime.Today.AddDays(100),
                Quantity = 50,
                Price = 9.99m,
                Notes = "Painkiller"
            };

            // Act
            var result = await service.AddMedicineAsync(dto);

            // Assert
            Assert.NotEqual(Guid.Empty, result.Id);
            Assert.Equal("Ibuprofen 400mg", result.FullName);
            Assert.Equal("Nurofen", result.Brand);
            Assert.Equal(50, result.Quantity);
            Assert.Equal(9.99m, result.Price);
            Assert.Single(repo.Medicines);
            Assert.Equal(result.Id, repo.Medicines[0].Id);
        }

        [Fact]
        public async Task GetMedicinesAsync_ShouldFilterByNameOrBrand()
        {
            // Arrange
            var repo = new FakeMedicineRepository();
            await repo.AddAsync(new Medicine { Id = Guid.NewGuid(), FullName = "Aspirin", Brand = "Bayer", Quantity = 100, Price = 5.0m, ExpiryDate = DateTime.Today.AddDays(50) });
            await repo.AddAsync(new Medicine { Id = Guid.NewGuid(), FullName = "Paracetamol", Brand = "Panadol", Quantity = 20, Price = 3.5m, ExpiryDate = DateTime.Today.AddDays(50) });
            
            var service = new MedicineService(repo);

            // Act
            var filteredByName = await service.GetMedicinesAsync("para");
            var filteredByBrand = await service.GetMedicinesAsync("Bayer");
            var all = await service.GetMedicinesAsync();

            // Assert
            Assert.Single(filteredByName);
            Assert.Equal("Paracetamol", filteredByName.First().FullName);

            Assert.Single(filteredByBrand);
            Assert.Equal("Aspirin", filteredByBrand.First().FullName);

            Assert.Equal(2, all.Count());
        }

        [Fact]
        public void MedicineEntity_IsLowStock_ShouldReturnTrueIfLessThanTen()
        {
            // Arrange
            var medLow = new Medicine { Quantity = 9 };
            var medOk = new Medicine { Quantity = 10 };

            // Act & Assert
            Assert.True(medLow.IsLowStock());
            Assert.False(medOk.IsLowStock());
        }

        [Fact]
        public void MedicineEntity_IsExpiringSoon_ShouldReturnTrueIfLessThanThirtyDays()
        {
            // Arrange
            var relativeDate = DateTime.Today;
            var medExpiring = new Medicine { ExpiryDate = relativeDate.AddDays(29) };
            var medOk = new Medicine { ExpiryDate = relativeDate.AddDays(30) };

            // Act & Assert
            Assert.True(medExpiring.IsExpiringSoon(relativeDate));
            Assert.False(medOk.IsExpiringSoon(relativeDate));
        }
    }
}
