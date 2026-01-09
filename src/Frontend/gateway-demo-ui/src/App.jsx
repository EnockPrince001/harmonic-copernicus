import { useState, useEffect, useCallback } from 'react'

// Gateway Configuration - Switch between these during presentation
const GATEWAYS = {
    yarp: {
        name: 'YARP',
        url: 'http://localhost:5000',
        port: 5000,
        description: 'Microsoft High-Performance Reverse Proxy',
        features: ['Native .NET', 'High Performance', 'Request Transforms', 'Load Balancing']
    },
    ocelot: {
        name: 'Ocelot',
        url: 'http://localhost:5001',
        port: 5001,
        description: '.NET API Gateway with built-in features',
        features: ['Easy Config', 'Rate Limiting', 'Request Aggregation', 'Built-in JWT']
    },
    kong: {
        name: 'Kong',
        url: 'http://localhost:8000',
        port: 8000,
        description: 'Industry-Standard API Gateway',
        features: ['Plugin Ecosystem', 'Admin API', 'Enterprise Ready', 'Multi-Platform']
    },
    apisix: {
        name: 'Apache APISIX',
        url: 'http://localhost:9080',
        port: 9080,
        description: 'Cloud-Native API Gateway',
        features: ['Hot Reload', 'Dashboard UI', 'Dynamic Config', 'High Performance']
    },
    direct: {
        name: 'Direct (No Gateway)',
        url: null,
        port: null,
        description: 'Direct connection to services for comparison',
        features: ['ProductService: 5010', 'OrderService: 5011']
    }
};

function App() {
    const [gateway, setGateway] = useState('yarp');
    const [products, setProducts] = useState([]);
    const [orders, setOrders] = useState([]);
    const [loading, setLoading] = useState({ products: false, orders: false });
    const [error, setError] = useState({ products: null, orders: null });
    const [lastResponse, setLastResponse] = useState(null);
    const [showAddProduct, setShowAddProduct] = useState(false);
    const [newProduct, setNewProduct] = useState({ name: '', description: '', price: '', stockQuantity: '' });

    const currentGateway = GATEWAYS[gateway];

    // Build API URL based on selected gateway
    const getApiUrl = useCallback((service, path) => {
        if (gateway === 'direct') {
            const port = service === 'products' ? 5010 : 5011;
            return `http://localhost:${port}/api/${service}${path}`;
        }
        return `${currentGateway.url}/api/${service}${path}`;
    }, [gateway, currentGateway]);

    // Fetch products
    const fetchProducts = useCallback(async () => {
        setLoading(prev => ({ ...prev, products: true }));
        setError(prev => ({ ...prev, products: null }));

        const startTime = performance.now();

        try {
            const response = await fetch(getApiUrl('products', ''));
            const endTime = performance.now();

            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            const data = await response.json();
            setProducts(data);

            // Capture response headers for inspection
            setLastResponse({
                endpoint: 'GET /api/products',
                time: Math.round(endTime - startTime),
                headers: {
                    'X-Gateway-Name': response.headers.get('X-Gateway-Name') || 'N/A',
                    'X-Gateway-Port': response.headers.get('X-Gateway-Port') || 'N/A',
                    'X-Service-Name': response.headers.get('X-Service-Name') || 'N/A',
                    'X-Service-Port': response.headers.get('X-Service-Port') || 'N/A',
                }
            });
        } catch (err) {
            setError(prev => ({ ...prev, products: err.message }));
        } finally {
            setLoading(prev => ({ ...prev, products: false }));
        }
    }, [getApiUrl]);

    // Fetch orders
    const fetchOrders = useCallback(async () => {
        setLoading(prev => ({ ...prev, orders: true }));
        setError(prev => ({ ...prev, orders: null }));

        const startTime = performance.now();

        try {
            const response = await fetch(getApiUrl('orders', ''));
            const endTime = performance.now();

            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            const data = await response.json();
            setOrders(data);

            setLastResponse({
                endpoint: 'GET /api/orders',
                time: Math.round(endTime - startTime),
                headers: {
                    'X-Gateway-Name': response.headers.get('X-Gateway-Name') || 'N/A',
                    'X-Gateway-Port': response.headers.get('X-Gateway-Port') || 'N/A',
                    'X-Service-Name': response.headers.get('X-Service-Name') || 'N/A',
                    'X-Service-Port': response.headers.get('X-Service-Port') || 'N/A',
                }
            });
        } catch (err) {
            setError(prev => ({ ...prev, orders: err.message }));
        } finally {
            setLoading(prev => ({ ...prev, orders: false }));
        }
    }, [getApiUrl]);

    // Add product
    const handleAddProduct = async (e) => {
        e.preventDefault();

        try {
            const response = await fetch(getApiUrl('products', ''), {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({
                    ...newProduct,
                    price: parseFloat(newProduct.price),
                    stockQuantity: parseInt(newProduct.stockQuantity)
                })
            });

            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            setShowAddProduct(false);
            setNewProduct({ name: '', description: '', price: '', stockQuantity: '' });
            fetchProducts();
        } catch (err) {
            alert('Failed to add product: ' + err.message);
        }
    };

    // Delete product
    const handleDeleteProduct = async (id) => {
        if (!confirm('Delete this product?')) return;

        try {
            const response = await fetch(getApiUrl('products', `/${id}`), { method: 'DELETE' });
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            fetchProducts();
        } catch (err) {
            alert('Failed to delete: ' + err.message);
        }
    };

    // Refresh data when gateway changes
    useEffect(() => {
        fetchProducts();
        fetchOrders();
    }, [gateway, fetchProducts, fetchOrders]);

    const getStatusBadge = (status) => {
        const statusLower = status.toLowerCase();
        return `badge badge-${statusLower}`;
    };

    return (
        <div className="app">
            {/* Header */}
            <header className="header">
                <h1>🌐 API Gateway Demo</h1>
                <p>R&D Session: Comparing API Gateway Solutions for .NET Microservices</p>
            </header>

            {/* Gateway Selector */}
            <div className="gateway-selector">
                {Object.entries(GATEWAYS).map(([key, gw]) => (
                    <button
                        key={key}
                        className={`gateway-btn ${key} ${gateway === key ? 'active' : ''}`}
                        onClick={() => setGateway(key)}
                    >
                        <span>{gw.name}</span>
                        <span className="port">{gw.port ? `Port ${gw.port}` : 'Multiple Ports'}</span>
                    </button>
                ))}
            </div>

            {/* Status Bar */}
            <div className="status-bar">
                <div className="status-indicator">
                    <div className={`status-dot ${error.products && error.orders ? 'error' : ''}`}></div>
                    <span>Current Gateway: <span className="current-gateway">{currentGateway.name}</span></span>
                </div>
                <span style={{ color: 'var(--text-secondary)' }}>{currentGateway.description}</span>
            </div>

            {/* Gateway Features */}
            <div className="gateway-features" style={{ marginBottom: '2rem', justifyContent: 'center' }}>
                {currentGateway.features.map((feature, i) => (
                    <span key={i} className="feature-tag">{feature}</span>
                ))}
            </div>

            {/* Response Inspector */}
            {lastResponse && (
                <div className="card" style={{ marginBottom: '2rem' }}>
                    <div className="card-header">
                        <h2>🔍 Response Inspector</h2>
                        <span className="response-time">{lastResponse.time}ms</span>
                    </div>
                    <div className="card-body">
                        <div className="response-inspector">
                            <div className="response-header">
                                <span>{lastResponse.endpoint}</span>
                            </div>
                            <div className="response-headers">
                                {Object.entries(lastResponse.headers).map(([key, value]) => (
                                    <div key={key}>
                                        <span className="key">{key}:</span> <span className="value">{value}</span>
                                    </div>
                                ))}
                            </div>
                        </div>
                    </div>
                </div>
            )}

            {/* Main Content */}
            <div className="content-grid">
                {/* Products Card */}
                <div className="card">
                    <div className="card-header">
                        <h2>📦 Products</h2>
                        <div style={{ display: 'flex', gap: '0.5rem' }}>
                            <button className="btn btn-secondary" onClick={fetchProducts}>Refresh</button>
                            <button className="btn btn-primary" onClick={() => setShowAddProduct(true)}>+ Add</button>
                        </div>
                    </div>
                    <div className="card-body">
                        {error.products && <div className="error-message">Error: {error.products}</div>}

                        {loading.products ? (
                            <div className="loading">
                                <div className="spinner"></div>
                                Loading products...
                            </div>
                        ) : (
                            <div className="table-container">
                                <table>
                                    <thead>
                                        <tr>
                                            <th>ID</th>
                                            <th>Name</th>
                                            <th>Price</th>
                                            <th>Stock</th>
                                            <th>Actions</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {products.map(product => (
                                            <tr key={product.id}>
                                                <td>{product.id}</td>
                                                <td>{product.name}</td>
                                                <td>${product.price?.toFixed(2)}</td>
                                                <td>{product.stockQuantity}</td>
                                                <td>
                                                    <button
                                                        className="btn btn-danger"
                                                        onClick={() => handleDeleteProduct(product.id)}
                                                        style={{ padding: '0.4rem 0.75rem', fontSize: '0.8rem' }}
                                                    >
                                                        Delete
                                                    </button>
                                                </td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        )}
                    </div>
                </div>

                {/* Orders Card */}
                <div className="card">
                    <div className="card-header">
                        <h2>📋 Orders</h2>
                        <button className="btn btn-secondary" onClick={fetchOrders}>Refresh</button>
                    </div>
                    <div className="card-body">
                        {error.orders && <div className="error-message">Error: {error.orders}</div>}

                        {loading.orders ? (
                            <div className="loading">
                                <div className="spinner"></div>
                                Loading orders...
                            </div>
                        ) : (
                            <div className="table-container">
                                <table>
                                    <thead>
                                        <tr>
                                            <th>ID</th>
                                            <th>Customer</th>
                                            <th>Total</th>
                                            <th>Status</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        {orders.map(order => (
                                            <tr key={order.id}>
                                                <td>#{order.id}</td>
                                                <td>{order.customerName}</td>
                                                <td>${order.totalAmount?.toFixed(2)}</td>
                                                <td><span className={getStatusBadge(order.status)}>{order.status}</span></td>
                                            </tr>
                                        ))}
                                    </tbody>
                                </table>
                            </div>
                        )}
                    </div>
                </div>
            </div>

            {/* Add Product Modal */}
            {showAddProduct && (
                <div className="modal-overlay" onClick={() => setShowAddProduct(false)}>
                    <div className="modal" onClick={e => e.stopPropagation()}>
                        <div className="modal-header">
                            <h3>Add New Product</h3>
                            <button className="modal-close" onClick={() => setShowAddProduct(false)}>&times;</button>
                        </div>
                        <form onSubmit={handleAddProduct}>
                            <div className="modal-body">
                                <div className="form-group">
                                    <label>Product Name</label>
                                    <input
                                        type="text"
                                        value={newProduct.name}
                                        onChange={e => setNewProduct({ ...newProduct, name: e.target.value })}
                                        required
                                    />
                                </div>
                                <div className="form-group">
                                    <label>Description</label>
                                    <input
                                        type="text"
                                        value={newProduct.description}
                                        onChange={e => setNewProduct({ ...newProduct, description: e.target.value })}
                                    />
                                </div>
                                <div className="form-group">
                                    <label>Price ($)</label>
                                    <input
                                        type="number"
                                        step="0.01"
                                        value={newProduct.price}
                                        onChange={e => setNewProduct({ ...newProduct, price: e.target.value })}
                                        required
                                    />
                                </div>
                                <div className="form-group">
                                    <label>Stock Quantity</label>
                                    <input
                                        type="number"
                                        value={newProduct.stockQuantity}
                                        onChange={e => setNewProduct({ ...newProduct, stockQuantity: e.target.value })}
                                        required
                                    />
                                </div>
                            </div>
                            <div className="modal-footer">
                                <button type="button" className="btn btn-secondary" onClick={() => setShowAddProduct(false)}>Cancel</button>
                                <button type="submit" className="btn btn-primary">Add Product</button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </div>
    )
}

export default App
