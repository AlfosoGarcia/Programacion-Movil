import {
  LayoutDashboard,
  Package,
  ShoppingCart,
  CreditCard,
  FileText,
} from "lucide-react";

import { NavLink } from "react-router-dom";

function Sidebar() {
  const menuItems = [
    {
      path: "/",
      label: "Dashboard",
      icon: LayoutDashboard,
    },
    {
      path: "/products",
      label: "Productos",
      icon: Package,
    },
    {
      path: "/orders",
      label: "Órdenes",
      icon: ShoppingCart,
    },
    {
      path: "/payments",
      label: "Pagos",
      icon: CreditCard,
    },
    {
      path: "/audit",
      label: "Auditoría",
      icon: FileText,
    },
  ];

  return (
    <aside className="sidebar">
      <div className="logo">
        <ShoppingCart size={28} />
        <span>Purchase Order</span>
      </div>

      <nav>
        {menuItems.map((item) => {
          const Icon = item.icon;

          return (
            <NavLink
              key={item.path}
              to={item.path}
              className={({ isActive }) =>
                isActive ? "nav-item active" : "nav-item"
              }
            >
              <Icon size={20} />
              <span>{item.label}</span>
            </NavLink>
          );
        })}
      </nav>
    </aside>
  );
}

export default Sidebar;