import React from "react";
import ReactDOM from "react-dom/client";
import { RouterProvider, createBrowserRouter } from "react-router-dom";
import "./index.css";

import RootLayout from "./navigation/RootLayout";
import HomePage from "./pages/HomePage";
import ShowsPage from "./pages/ShowsPage";
import ReservationPage from "./pages/ReservationPage";
import LoginPage from "./pages/LoginPage";
import PaymentResultPage from "./pages/PaymentResultPage";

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
        path: "/login",
        element: <LoginPage />,
      },
      {
        path: "/payment-result",
        element: <PaymentResultPage />,
      },
    ],
  },
]);

ReactDOM.createRoot(document.getElementById("root")!).render(
  <React.StrictMode>
    <RouterProvider router={browserRouter} />
  </React.StrictMode>
);
