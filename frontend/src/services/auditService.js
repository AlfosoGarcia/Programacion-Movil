import api from "./api";

export const getAuditLogs = async () => {
  const response = await api.get("/auditlogs");
  return response.data;
};

export const getAuditLogsByOrder = async (orderId) => {
  const response = await api.get(`/auditlogs/order/${orderId}`);
  return response.data;
};