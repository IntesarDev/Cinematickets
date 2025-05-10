import React from "react";
import ReactDOM from "react-dom/client";
import { RouterProvider, createBrowserRouter } from "react-router-dom";
import "./index.css";

import RootLayout from "./navigation/RootLayout";
import HomePage from "./pages/HomePage";
import ShowsPage from "./pages/ShowsPage";
import ReservationPage from "./pages/ReservationPage";
import PaymentResultPage from "./pages/PaymentResultPage";
import CallbackPage from "./pages/CallbackPage";
import { AuthProvider } from "./contexts/AuthContext";
import ProtectedRoute from "./navigation/ProtectedRoute";
import AdminPage from "./pages/AdminPage";

const browserRouter = createBrowserRouter([
  {
    path: "/",
    element: <RootLayout />,
    children: [
      {
        index: true,
        element: <HomePage />,
      },
      {
        path: "/shows",
        element: <ShowsPage />,
      },
      {
        path: "/reservation/movie/:movieId", // مسار لحجز فيلم
        element: <ReservationPage />,
      },
      {
        path: "/reservation/show/:showId", // مسار لحجز عرض مباشر
        element: <ReservationPage />,
      },
      {
        path: "/payment-result",
        element: <PaymentResultPage />,
      },
      {
        path: "/callback",
        element: <CallbackPage />
      }
      ,
      {
        path: "/admin",
        element: (
          <ProtectedRoute>
            <AdminPage />
          </ProtectedRoute>
        ),
      }

    ],
  },
]);

ReactDOM.createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <AuthProvider>
      <RouterProvider router={browserRouter} />
    </AuthProvider>
  </React.StrictMode>
);
