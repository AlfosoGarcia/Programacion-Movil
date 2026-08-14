import {
  Package,
  ShoppingCart,
  CreditCard,
  FileText,
} from "lucide-react";

function Dashboard() {
  return (
    <div>
      <div className="page-header">
        <div>
          <h1>Dashboard</h1>
          <p>Resumen del sistema de órdenes de compra</p>
        </div>
      </div>

      <div className="stats-grid">
        <div className="stat-card">
          <Package size={30} />
          <div>
            <span>Productos</span>
            <strong>0</strong>
          </div>
        </div>

        <div className="stat-card">
          <ShoppingCart size={30} />
          <div>
            <span>Órdenes</span>
            <strong>0</strong>
          </div>
        </div>

        <div className="stat-card">
          <CreditCard size={30} />
          <div>
            <span>Pagos</span>
            <strong>0</strong>
          </div>
        </div>

        <div className="stat-card">
          <FileText size={30} />
          <div>
            <span>Auditorías</span>
            <strong>0</strong>
          </div>
        </div>
      </div>
    </div>
  );
}

export default Dashboard;