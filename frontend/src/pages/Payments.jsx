import { useState } from "react";
import { confirmPayment } from "../services/paymentService";

function Payments() {
  const [orderId, setOrderId] = useState("");
  const [reference, setReference] = useState("");
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handlePayment = async (event) => {
    event.preventDefault();

    setMessage("");
    setError("");

    if (!orderId || !reference) {
      setError(
        "Debes ingresar el ID de la orden y la referencia del pago."
      );

      return;
    }

    try {
      setLoading(true);

      const result = await confirmPayment(
        orderId,
        reference
      );

      setMessage(
        `Pago confirmado correctamente para la orden #${result.orderId}.`
      );

      setOrderId("");
      setReference("");
    } catch (error) {
      console.error(error);

      if (error.response?.data?.message) {
        setError(error.response.data.message);
      } else {
        setError("No se pudo confirmar el pago.");
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <div className="page-header">
        <div>
          <h1>Pagos</h1>
          <p>Confirmación de pagos de órdenes</p>
        </div>
      </div>

      <div className="form-card">
        <h2>Confirmar pago</h2>

        <form onSubmit={handlePayment}>
          <div className="form-group">
            <label>ID de la orden</label>

            <input
              type="number"
              value={orderId}
              onChange={(e) =>
                setOrderId(e.target.value)
              }
              placeholder="Ej. 1"
            />
          </div>

          <div className="form-group">
            <label>Referencia de pago</label>

            <input
              type="text"
              value={reference}
              onChange={(e) =>
                setReference(e.target.value)
              }
              placeholder="Ej. PAY-2026-0001"
            />
          </div>

          {message && (
            <div className="success-message">
              {message}
            </div>
          )}

          {error && (
            <div className="error-message">
              {error}
            </div>
          )}

          <button
            type="submit"
            className="btn-primary"
            disabled={loading}
          >
            {loading
              ? "Procesando..."
              : "Confirmar pago"}
          </button>
        </form>
      </div>
    </div>
  );
}

export default Payments;