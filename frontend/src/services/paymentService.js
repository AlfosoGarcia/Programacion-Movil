import api from "./api";

export const confirmPayment = async (orderId, paymentReference) => {
  const response = await api.post(
    `/orders/${orderId}/confirm-payment`,
    {
      paymentReference,
    }
  );

  return response.data;
};