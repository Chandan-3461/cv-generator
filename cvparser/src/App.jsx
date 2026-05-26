import React from "react";
import {
  BrowserRouter as Router,
  Routes,
  Route,
  Navigate,
} from "react-router-dom";
import { Toaster } from "react-hot-toast";
import ResumeBuilder from "./pages/Resume";

function App() {
  return (
      <Router>
        <div className="min-h-screen flex flex-col bg-gradient-to-br from-gray-100 to-gray-200">

          <Toaster position="top-right" />

          <Routes>
            <Route path="/" element={<ResumeBuilder/>}/>
          </Routes>

        </div>
      </Router>
  );
}

export default App;
