import { Outlet } from "react-router-dom";
import Header from "../components/Header";


const RootLayout = () => {
  return (
    <div className="flex flex-col min-h-screen">
      <Header />
      <main className="flex-grow container mx-auto p-4">
        <Outlet />
      </main>
    </div>
  );
};

export default RootLayout;
