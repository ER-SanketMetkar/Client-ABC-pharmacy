const { useState, useEffect } = React;

function App() {
    // Navigation and tab state
    const [activeTab, setActiveTab] = useState('inventory'); // 'inventory' or 'sales'
    
    // Core Data States
    const [medicines, setMedicines] = useState([]);
    const [sales, setSales] = useState([]);
    const [loading, setLoading] = useState(true);
    const [searchQuery, setSearchQuery] = useState('');
    
    // Modal & Form States
    const [isAddModalOpen, setIsAddModalOpen] = useState(false);
    const [isSellModalOpen, setIsSellModalOpen] = useState(false);
    const [selectedMedicine, setSelectedMedicine] = useState(null);
    const [sellQuantity, setSellQuantity] = useState(1);
    
    // Add Medicine Form Fields
    const [addForm, setAddForm] = useState({
        fullName: '',
        notes: '',
        expiryDate: '',
        quantity: 0,
        price: '',
        brand: ''
    });
    
    // Errors & feedback
    const [formErrors, setFormErrors] = useState({});
    const [apiError, setApiError] = useState('');

    // Fetch initial data
    useEffect(() => {
        const initData = async () => {
            setLoading(true);
            await Promise.all([fetchMedicines(), fetchSales()]);
            setLoading(false);
        };
        initData();
    }, []);

    // API: Fetch medicines list
    const fetchMedicines = async (search = '') => {
        try {
            const url = search ? `/api/medicines?search=${encodeURIComponent(search)}` : '/api/medicines';
            const response = await fetch(url);
            if (response.ok) {
                const data = await response.json();
                setMedicines(data);
            } else {
                console.error("Failed to load medicines list.");
            }
        } catch (err) {
            console.error("Network error while loading medicines:", err);
        }
    };

    // API: Fetch sales log
    const fetchSales = async () => {
        try {
            const response = await fetch('/api/sales');
            if (response.ok) {
                const data = await response.json();
                setSales(data);
            } else {
                console.error("Failed to load sales log.");
            }
        } catch (err) {
            console.error("Network error while loading sales:", err);
        }
    };

    // Handle real-time search filtering via API
    const handleSearch = (e) => {
        const val = e.target.value;
        setSearchQuery(val);
        fetchMedicines(val);
    };

    // Form validation for adding medicine
    const validateAddForm = () => {
        const errors = {};
        if (!addForm.fullName.trim()) errors.fullName = "Medicine Name is required.";
        if (!addForm.brand.trim()) errors.brand = "Brand name is required.";
        if (!addForm.expiryDate) {
            errors.expiryDate = "Expiry Date is required.";
        } else {
            const expDate = new Date(addForm.expiryDate);
            if (isNaN(expDate.getTime())) {
                errors.expiryDate = "Please select a valid date.";
            }
        }
        if (addForm.quantity < 0) errors.quantity = "Quantity must be 0 or greater.";
        if (!addForm.price || parseFloat(addForm.price) <= 0) {
            errors.price = "Price must be greater than 0.";
        }
        setFormErrors(errors);
        return Object.keys(errors).length === 0;
    };

    // API: Create new medicine
    const handleAddMedicineSubmit = async (e) => {
        e.preventDefault();
        setApiError('');
        
        if (!validateAddForm()) return;
        
        try {
            const response = await fetch('/api/medicines', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    fullName: addForm.fullName,
                    notes: addForm.notes,
                    expiryDate: new Date(addForm.expiryDate).toISOString(),
                    quantity: parseInt(addForm.quantity),
                    price: parseFloat(addForm.price),
                    brand: addForm.brand
                })
            });

            if (response.ok) {
                // Success path
                setAddForm({
                    fullName: '',
                    notes: '',
                    expiryDate: '',
                    quantity: 0,
                    price: '',
                    brand: ''
                });
                setIsAddModalOpen(false);
                fetchMedicines(searchQuery);
            } else {
                const errData = await response.json();
                setApiError(errData.message || "Failed to add medicine. Check inputs.");
            }
        } catch (err) {
            setApiError("Network error. Could not connect to API.");
        }
    };

    // Open Sell Modal
    const openSellModal = (medicine) => {
        setSelectedMedicine(medicine);
        setSellQuantity(1);
        setApiError('');
        setIsSellModalOpen(true);
    };

    // API: Record a medicine sale
    const handleRecordSaleSubmit = async (e) => {
        e.preventDefault();
        setApiError('');
        
        if (sellQuantity < 1) {
            setApiError("Quantity must be at least 1.");
            return;
        }

        if (selectedMedicine && sellQuantity > selectedMedicine.quantity) {
            setApiError(`Cannot sell more than available stock (${selectedMedicine.quantity} units).`);
            return;
        }

        try {
            const response = await fetch('/api/sales', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    medicineId: selectedMedicine.id,
                    quantitySold: parseInt(sellQuantity)
                })
            });

            if (response.ok) {
                setIsSellModalOpen(false);
                setSelectedMedicine(null);
                // Refresh data
                await Promise.all([fetchMedicines(searchQuery), fetchSales()]);
            } else {
                const errData = await response.json();
                setApiError(errData.message || "Failed to complete sale transaction.");
            }
        } catch (err) {
            setApiError("Network error. Transaction failed.");
        }
    };

    // Helper calculations for summary dashboard
    const totalInventoryCount = medicines.reduce((sum, item) => sum + item.quantity, 0);
    const lowStockCount = medicines.filter(m => m.isLowStock).length;
    const expiringSoonCount = medicines.filter(m => m.isExpiringSoon).length;
    const totalSalesAmount = sales.reduce((sum, item) => sum + item.totalPrice, 0);

    return (
        <div className="app-container">
            {/* Header Area */}
            <header className="app-header">
                <div className="header-title-container">
                    <i className="fa-solid fa-prescription-bottle-medical logo-icon"></i>
                    <div>
                        <h1 className="app-title">ABC Pharmacy</h1>
                        <p className="app-subtitle">Medicine Tracker & Sales System</p>
                    </div>
                </div>
                <nav className="app-nav">
                    <button 
                        className={`nav-btn ${activeTab === 'inventory' ? 'active' : ''}`}
                        onClick={() => setActiveTab('inventory')}
                    >
                        <i className="fa-solid fa-boxes-stacked"></i> Inventory
                    </button>
                    <button 
                        className={`nav-btn ${activeTab === 'sales' ? 'active' : ''}`}
                        onClick={() => setActiveTab('sales')}
                    >
                        <i className="fa-solid fa-receipt"></i> Sales Ledger
                    </button>
                </nav>
            </header>

            {/* Summary Indicators */}
            <section className="summary-grid">
                <div className="summary-card">
                    <div className="card-icon blue">
                        <i className="fa-solid fa-capsules"></i>
                    </div>
                    <div className="card-details">
                        <span className="card-label">Total Medicines</span>
                        <span className="card-value">{totalInventoryCount}</span>
                    </div>
                </div>
                <div className="summary-card">
                    <div className="card-icon yellow">
                        <i className="fa-solid fa-triangle-exclamation"></i>
                    </div>
                    <div className="card-details">
                        <span className="card-label">Low Stock (&lt; 10)</span>
                        <span className="card-value">{lowStockCount}</span>
                    </div>
                </div>
                <div className="summary-card">
                    <div className="card-icon red">
                        <i className="fa-solid fa-calendar-times"></i>
                    </div>
                    <div className="card-details">
                        <span className="card-label">Expiring Soon (&lt; 30d)</span>
                        <span className="card-value">{expiringSoonCount}</span>
                    </div>
                </div>
                <div className="summary-card">
                    <div className="card-icon green">
                        <i className="fa-solid fa-coins"></i>
                    </div>
                    <div className="card-details">
                        <span className="card-label">Total Revenue</span>
                        <span className="card-value">${totalSalesAmount.toFixed(2)}</span>
                    </div>
                </div>
            </section>

            {/* Tab: Inventory Panel */}
            {activeTab === 'inventory' && (
                <div>
                    <div className="control-panel">
                        <div className="search-box">
                            <i className="fa-solid fa-magnifying-glass search-icon"></i>
                            <input 
                                type="text"
                                className="search-input"
                                placeholder="Search by name, brand..."
                                value={searchQuery}
                                onChange={handleSearch}
                            />
                        </div>
                        <button className="btn-primary" onClick={() => {
                            setApiError('');
                            setFormErrors({});
                            setIsAddModalOpen(true);
                        }}>
                            <i className="fa-solid fa-plus"></i> Add New Medicine
                        </button>
                    </div>

                    {loading ? (
                        <div style={{ textAlign: 'center', padding: '40px' }}>
                            <div className="spinner" style={{ margin: '0 auto 16px' }}></div>
                            <p>Fetching inventory...</p>
                        </div>
                    ) : (
                        <div className="table-container">
                            <table className="app-table">
                                <thead>
                                    <tr>
                                        <th>Name</th>
                                        <th>Brand</th>
                                        <th>Expiry Date</th>
                                        <th>Stock Qty</th>
                                        <th>Unit Price</th>
                                        <th>Alert Status</th>
                                        <th style={{ textAlign: 'right' }}>Actions</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {medicines.length === 0 ? (
                                        <tr>
                                            <td colSpan="7">
                                                <div className="empty-state">
                                                    <i className="fa-solid fa-box-open empty-state-icon"></i>
                                                    <div className="empty-state-title">No Medicines Available</div>
                                                    <p>Try searching for a different term or register a new medicine.</p>
                                                </div>
                                            </td>
                                        </tr>
                                    ) : (
                                        medicines.map((item) => {
                                            // Determine rows color backgrounds as per requirements
                                            let rowClass = "";
                                            if (item.isExpiringSoon) {
                                                rowClass = "row-warning-expiry"; // Red background
                                            } else if (item.isLowStock) {
                                                rowClass = "row-warning-stock"; // Yellow background
                                            }

                                            return (
                                                <tr key={item.id} className={rowClass}>
                                                    <td><strong>{item.fullName}</strong></td>
                                                    <td>{item.brand}</td>
                                                    <td>{new Date(item.expiryDate).toLocaleDateString(undefined, { year: 'numeric', month: 'short', day: 'numeric' })}</td>
                                                    <td>{item.quantity}</td>
                                                    <td>${item.price.toFixed(2)}</td>
                                                    <td>
                                                        {item.isExpiringSoon && (
                                                            <span className="badge red" title="Expiring soon! &lt; 30 Days left.">
                                                                <i className="fa-solid fa-circle-exclamation"></i> Near Expiry
                                                            </span>
                                                        )}
                                                        {!item.isExpiringSoon && item.isLowStock && (
                                                            <span className="badge yellow" title="Restock required. Stock level &lt; 10.">
                                                                <i className="fa-solid fa-triangle-exclamation"></i> Low Stock
                                                            </span>
                                                        )}
                                                        {!item.isExpiringSoon && !item.isLowStock && (
                                                            <span className="badge green">
                                                                <i className="fa-solid fa-circle-check"></i> Healthy
                                                            </span>
                                                        )}
                                                    </td>
                                                    <td style={{ textAlign: 'right' }}>
                                                        <button 
                                                            className="btn-action-sell"
                                                            disabled={item.quantity === 0 || new Date(item.expiryDate) < new Date()}
                                                            onClick={() => openSellModal(item)}
                                                            title={
                                                                item.quantity === 0 ? "Out of Stock" : 
                                                                new Date(item.expiryDate) < new Date() ? "Cannot sell expired stock" : "Sell medicine"
                                                            }
                                                        >
                                                            <i className="fa-solid fa-cart-shopping"></i> Sell
                                                        </button>
                                                    </td>
                                                </tr>
                                            );
                                        })
                                    )}
                                </tbody>
                            </table>
                        </div>
                    )}
                </div>
            )}

            {/* Tab: Sales Ledger Panel */}
            {activeTab === 'sales' && (
                <div>
                    <div className="control-panel">
                        <h2>Sales Ledger & Transactions</h2>
                    </div>

                    <div className="table-container">
                        <table className="app-table">
                            <thead>
                                <tr>
                                    <th>Transaction Date</th>
                                    <th>Medicine Name</th>
                                    <th>Qty Sold</th>
                                    <th>Unit Price</th>
                                    <th>Total Value</th>
                                    <th>Receipt Ref</th>
                                </tr>
                            </thead>
                            <tbody>
                                {sales.length === 0 ? (
                                    <tr>
                                        <td colSpan="6">
                                            <div className="empty-state">
                                                <i className="fa-solid fa-file-invoice-dollar empty-state-icon"></i>
                                                <div className="empty-state-title">No Transactions Recorded</div>
                                                <p>Proceed to inventory and click 'Sell' on a medicine to register sales.</p>
                                            </div>
                                        </td>
                                    </tr>
                                ) : (
                                    sales.map((sale) => (
                                        <tr key={sale.id}>
                                            <td>{new Date(sale.saleDate).toLocaleString()}</td>
                                            <td><strong>{sale.medicineName}</strong></td>
                                            <td>{sale.quantitySold}</td>
                                            <td>${sale.pricePerUnit.toFixed(2)}</td>
                                            <td><span style={{ color: 'var(--success)', fontWeight: '600' }}>+${sale.totalPrice.toFixed(2)}</span></td>
                                            <td><code style={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>{sale.id.substring(0, 8).toUpperCase()}</code></td>
                                        </tr>
                                    ))
                                )}
                            </tbody>
                        </table>
                    </div>
                </div>
            )}

            {/* Modal: Add Medicine */}
            {isAddModalOpen && (
                <div className="modal-overlay">
                    <div className="modal-content">
                        <div className="modal-header">
                            <h3 className="modal-title">Register New Medicine</h3>
                            <button className="modal-close-btn" onClick={() => setIsAddModalOpen(false)}>&times;</button>
                        </div>
                        <form onSubmit={handleAddMedicineSubmit}>
                            {apiError && (
                                <div className="api-error-alert">
                                    <i className="fa-solid fa-triangle-exclamation"></i>
                                    <span>{apiError}</span>
                                </div>
                            )}

                            <div className="form-group">
                                <label className="form-label">Full Name of Medicine *</label>
                                <input 
                                    type="text" 
                                    className="form-input" 
                                    placeholder="e.g. Paracetamol 500mg"
                                    value={addForm.fullName}
                                    onChange={(e) => setAddForm({...addForm, fullName: e.target.value})}
                                />
                                {formErrors.fullName && <span className="validation-error">{formErrors.fullName}</span>}
                            </div>

                            <div className="form-row">
                                <div className="form-group">
                                    <label className="form-label">Brand / Manufacturer *</label>
                                    <input 
                                        type="text" 
                                        className="form-input" 
                                        placeholder="e.g. GSK"
                                        value={addForm.brand}
                                        onChange={(e) => setAddForm({...addForm, brand: e.target.value})}
                                    />
                                    {formErrors.brand && <span className="validation-error">{formErrors.brand}</span>}
                                </div>

                                <div className="form-group">
                                    <label className="form-label">Expiry Date *</label>
                                    <input 
                                        type="date" 
                                        className="form-input" 
                                        value={addForm.expiryDate}
                                        onChange={(e) => setAddForm({...addForm, expiryDate: e.target.value})}
                                    />
                                    {formErrors.expiryDate && <span className="validation-error">{formErrors.expiryDate}</span>}
                                </div>
                            </div>

                            <div className="form-row">
                                <div className="form-group">
                                    <label className="form-label">Quantity in Stock *</label>
                                    <input 
                                        type="number" 
                                        className="form-input" 
                                        min="0"
                                        value={addForm.quantity}
                                        onChange={(e) => setAddForm({...addForm, quantity: parseInt(e.target.value) || 0})}
                                    />
                                    {formErrors.quantity && <span className="validation-error">{formErrors.quantity}</span>}
                                </div>

                                <div className="form-group">
                                    <label className="form-label">Price Per Unit ($) *</label>
                                    <input 
                                        type="number" 
                                        step="0.01" 
                                        className="form-input" 
                                        placeholder="0.00"
                                        value={addForm.price}
                                        onChange={(e) => setAddForm({...addForm, price: e.target.value})}
                                    />
                                    {formErrors.price && <span className="validation-error">{formErrors.price}</span>}
                                </div>
                            </div>

                            <div className="form-group">
                                <label className="form-label">Notes</label>
                                <textarea 
                                    className="form-input" 
                                    rows="3" 
                                    placeholder="Dosage instructions, side effects warnings, storage conditions..."
                                    style={{ resize: 'none' }}
                                    value={addForm.notes}
                                    onChange={(e) => setAddForm({...addForm, notes: e.target.value})}
                                ></textarea>
                                {formErrors.notes && <span className="validation-error">{formErrors.notes}</span>}
                            </div>

                            <div className="modal-footer">
                                <button type="button" className="btn-secondary" onClick={() => setIsAddModalOpen(false)}>Cancel</button>
                                <button type="submit" className="btn-primary">Register Medicine</button>
                            </div>
                        </form>
                    </div>
                </div>
            )}

            {/* Modal: Record Sale */}
            {isSellModalOpen && selectedMedicine && (
                <div className="modal-overlay">
                    <div className="modal-content">
                        <div className="modal-header">
                            <h3 className="modal-title">Record Medicine Sale</h3>
                            <button className="modal-close-btn" onClick={() => setIsSellModalOpen(false)}>&times;</button>
                        </div>
                        <form onSubmit={handleRecordSaleSubmit}>
                            {apiError && (
                                <div className="api-error-alert">
                                    <i className="fa-solid fa-triangle-exclamation"></i>
                                    <span>{apiError}</span>
                                </div>
                            )}

                            <div style={{ marginBottom: '20px', padding: '16px', background: 'var(--bg-surface-elevated)', borderRadius: 'var(--border-radius)', border: '1px solid var(--border-color)' }}>
                                <h4 style={{ fontSize: '1.05rem', marginBottom: '8px' }}>{selectedMedicine.fullName}</h4>
                                <p style={{ fontSize: '0.85rem', color: 'var(--text-secondary)' }}>Brand: {selectedMedicine.brand}</p>
                                <p style={{ fontSize: '0.85rem', color: 'var(--text-secondary)' }}>Available Stock: <strong>{selectedMedicine.quantity} units</strong></p>
                                <p style={{ fontSize: '0.85rem', color: 'var(--text-secondary)' }}>Unit Price: <strong>${selectedMedicine.price.toFixed(2)}</strong></p>
                            </div>

                            <div className="form-group">
                                <label className="form-label">Quantity to Sell *</label>
                                <input 
                                    type="number" 
                                    className="form-input" 
                                    min="1" 
                                    max={selectedMedicine.quantity}
                                    value={sellQuantity}
                                    onChange={(e) => setSellQuantity(parseInt(e.target.value) || 1)}
                                />
                            </div>

                            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', margin: '20px 0', fontSize: '1.1rem' }}>
                                <span>Total Price:</span>
                                <strong style={{ color: 'var(--success)', fontSize: '1.4rem' }}>
                                    ${(selectedMedicine.price * sellQuantity).toFixed(2)}
                                </strong>
                            </div>

                            <div className="modal-footer">
                                <button type="button" className="btn-secondary" onClick={() => setIsSellModalOpen(false)}>Cancel</button>
                                <button type="submit" className="btn-primary">Confirm Sale</button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    );
}

// Mount the App
const root = ReactDOM.createRoot(document.getElementById('root'));
root.render(<App />);
