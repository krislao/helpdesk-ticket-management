import { useEffect, useState } from "react";
import "./App.css";

interface HealthResponse {
  status: string;
  application: string;
  timestamp: string;
}

function App() {
  const [health, setHealth] = useState<HealthResponse | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    fetch("http://localhost:5000/api/health")
      .then((response) => {
        if (!response.ok) {
          throw new Error("Unable to fetch health status");
        }
        return response.json();
      })
      .then((data) => setHealth(data))
      .catch((error) => setError(error.message));
  }, []);

  return (
    <div>
      <h1>Help Desk / Ticket Management System</h1>
      <h2>Backend API Connection</h2>

      {health && (
        <div>
          <p>Status: {health.status}</p>
          <p>Application: {health.application}</p>
          <p>Timestamp: {health.timestamp}</p>
        </div>
      )}
      {error && <p style={{ color: "red" }}>API Error: {error}</p>}

      {!health && !error && <p>Connecting to API...</p>}
    </div>
  );
}

export default App;
