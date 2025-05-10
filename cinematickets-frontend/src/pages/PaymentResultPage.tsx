import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

type PaymentStatusResponse = {
  status: string;
  isPaid: boolean;
  amount: number;
  description: string;
  ticketUrl: string | null;
};

const PaymentResultPage = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [paymentData, setPaymentData] = useState<PaymentStatusResponse | null>(null);
  const [paymentId, setPaymentId] = useState<string | null>(null);

  useEffect(() => {
  const id = localStorage.getItem("paymentId");
  setPaymentId(id);

  if (!id) {
    setLoading(false);
    return;
  }

  const checkPaymentStatus = async () => {
    try {
      const response = await fetch(`/api/payments/${id}`);
      if (!response.ok) throw new Error("Failed to check payment status");

      const data: PaymentStatusResponse = await response.json();
      setPaymentData(data);

      // فقط امسح الـ ID إذا نجحنا فعلاً باستلام البيانات
      if (data && data.isPaid) {
        localStorage.removeItem("paymentId");
      }
    } catch (error) {
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  checkPaymentStatus();
}, []);


  const handleBackHome = () => {
    // ✅ نحذف الـ paymentId لما يرجع المستخدم للصفحة الرئيسية
    localStorage.removeItem("paymentId");
    navigate("/");
  };

  if (loading) {
    return <div className="text-center mt-10 text-xl font-bold">Checking payment...</div>;
  }

  if (!paymentId || !paymentData) {
    return (
      <div className="text-center mt-10">
        <h1 className="text-3xl font-bold text-red-600 mb-4">Payment Failed ❌</h1>
        <p className="text-lg mb-4">Unfortunately, something went wrong with your payment.</p>
        <button
          onClick={handleBackHome}
          className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-6 rounded"
        >
          Back to Home
        </button>
      </div>
    );
  }

  if (!paymentData.isPaid) {
    return (
      <div className="text-center mt-10">
        <h1 className="text-3xl font-bold text-red-600 mb-4">Payment Not Completed ❌</h1>
        <p className="text-lg mb-4">Your payment was not successful.</p>
        <button
          onClick={handleBackHome}
          className="bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-6 rounded"
        >
          Back to Home
        </button>
      </div>
    );
  }

  return (
    <div className="text-center mt-10">
      <h1 className="text-3xl font-bold text-green-600 mb-4">Payment Successful 🎉</h1>
      <p className="text-lg mb-4">{paymentData.description}</p>
      <p className="text-xl font-bold mt-6 text-green-700">Amount Paid: €{paymentData.amount.toFixed(2)}</p>

      {paymentData.ticketUrl && (
        <div className="mt-6">
          <a
            href={paymentData.ticketUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="inline-block mt-4 bg-green-600 hover:bg-green-700 text-white font-bold py-2 px-6 rounded"
          >
            Download Your Ticket 🎟️
          </a>
        </div>
      )}

      <button
        onClick={handleBackHome}
        className="mt-8 bg-blue-600 hover:bg-blue-700 text-white font-bold py-2 px-6 rounded"
      >
        Back to Home
      </button>
    </div>
  );
};

export default PaymentResultPage;
