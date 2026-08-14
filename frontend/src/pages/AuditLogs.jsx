import { useEffect, useState } from "react";
import { getAuditLogs } from "../services/auditService";

function AuditLogs() {
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadLogs();
  }, []);

  const loadLogs = async () => {
    try {
      const data = await getAuditLogs();
      setLogs(data);
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <div className="page-header">
        <div>
          <h1>Auditoría</h1>
          <p>Historial de eventos del sistema</p>
        </div>
      </div>

      {loading ? (
        <p>Cargando auditoría...</p>
      ) : (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Orden</th>
                <th>Acción</th>
                <th>Descripción</th>
                <th>Fecha</th>
              </tr>
            </thead>

            <tbody>
              {logs.map((log) => (
                <tr key={log.id}>
                  <td>{log.id}</td>
                  <td>#{log.orderId}</td>
                  <td>
                    <span className="status paid">
                      {log.action}
                    </span>
                  </td>
                  <td>{log.description}</td>
                  <td>
                    {new Date(
                      log.createdAt
                    ).toLocaleString()}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

export default AuditLogs;