import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";

type MovieShow = {
  id: number;
  movieTitle: string;
  movieDescription: string;
  durationInMinutes: number;
  posterUrl: string;
  cinemaHallName: string;
  startTime: string;
  endTime: string;
};

type Seat = {
  seatId: number;
  seatNumber: string;
  seatType: "Standard" | "VIP";
  isAvailable: boolean;
};

type SeatPrice = {
  seatId: number;
  seatNumber: string;
  seatType: string;
  price: number;
};

type ReservationQuote = {
  id: string;
  movieShowId: number;
  movieTitle: string;
  cinemaHallName: string;
  startTime: string;
  totalPrice: number;
  seatPrices: SeatPrice[];
  note: string;
};

const ReservationPage = () => {
  const { movieId, showId } = useParams<{ movieId?: string; showId?: string }>();
  const navigate = useNavigate();

  const [movieShows, setMovieShows] = useState<MovieShow[]>([]);
  const [selectedShowId, setSelectedShowId] = useState<number | null>(null);
  const [seats, setSeats] = useState<Seat[]>([]);
  const [selectedSeats, setSelectedSeats] = useState<number[]>([]);
  const [reservationQuote, setReservationQuote] = useState<ReservationQuote | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchMovieShows = async () => {
      try {
        let url = "";

        if (movieId) {
          url = `/api/movieshows/by-movie/${movieId}`;
        } else if (showId) {
          url = `/api/movieshows/${showId}`;
        } else {
          throw new Error("Invalid parameters");
        }

        const response = await fetch(url);
        if (!response.ok) throw new Error("Failed to fetch movie shows");

        const data = await response.json();
        if (Array.isArray(data)) {
          setMovieShows(data);
        } else {
          setMovieShows([data]);
          setSelectedShowId(data.id);
        }
      } catch (err: any) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };

    fetchMovieShows();
  }, [movieId, showId]);

  useEffect(() => {
    const fetchSeats = async () => {
      if (!selectedShowId) return;

      try {
        const response = await fetch(`/api/seats/${selectedShowId}`);
        const data = await response.json();

        if (!response.ok) throw new Error(data.message || "Failed to fetch seats");
        if (!data.seats) throw new Error("Invalid response format: 'seats' not found");

        setSeats(data.seats);
      } catch (err: any) {
        console.error(err);
        setError(err.message);
      }
    };

    fetchSeats();
  }, [selectedShowId]);

  const toggleSeatSelection = (seatId: number) => {
    setSelectedSeats((prev) =>
      prev.includes(seatId)
        ? prev.filter((id) => id !== seatId)
        : [...prev, seatId]
    );
  };

  const handleCreateReservationQuote = async () => {
    if (!selectedShowId || selectedSeats.length === 0) {
      alert("Please select a show and seats first!");
      return;
    }

    try {
      const response = await fetch("/api/reservations/quote", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
          movieShowId: selectedShowId,
          seatIds: selectedSeats,
        }),
      });

      const text = await response.text();
      if (!text) throw new Error("Empty response from server");

      const data = JSON.parse(text);

      if (!response.ok) {
        throw new Error(data.message || "Failed to create reservation quote");
      }

      setReservationQuote(data);
    } catch (error: any) {
      console.error(error);
      alert("Error: " + error.message);
    }
  };

  const handleProceedToPayment = async () => {
  if (!reservationQuote) return;

  try {
    const response = await fetch(`/api/payments/${reservationQuote.id}`, {
      method: "POST",
    });

    const text = await response.text();
    if (!text) throw new Error("Empty response from server");

    let data;
    try {
      data = JSON.parse(text);
    } catch {
      throw new Error(text); // إذا الرد مو JSON، نعرضه كنص خام
    }

    if (!response.ok) {
      throw new Error(data.message || "Failed to get payment link");
    }

    const { molliePaymentUrl, molliePaymentId } = data;
    localStorage.setItem("paymentId", molliePaymentId);
    window.location.href = molliePaymentUrl;
  } catch (error: any) {
    console.error("⛔ Payment creation failed:", error);
    alert("❌ Payment creation failed: " + error.message);
  }
};


  if (loading) return <p className="text-center mt-8">Loading...</p>;
  if (error) return <p className="text-center text-red-500 mt-8">Error: {error}</p>;

  const movie = movieShows[0];

  return (
    <div className="max-w-5xl mx-auto p-6">
      <img
        src={movie.posterUrl}
        alt={movie.movieTitle}
        className="w-full h-80 object-cover rounded mb-6"
      />
      <h2 className="text-3xl font-bold mb-2">{movie.movieTitle}</h2>
      <p className="text-gray-700 mb-4">{movie.movieDescription}</p>
      <p className="text-gray-500 mb-6">
        Duration: {movie.durationInMinutes} minutes
      </p>

      {movieId && (
        <div className="mb-6">
          <label className="block mb-2 font-semibold">Select a Show:</label>
          <select
            value={selectedShowId ?? ""}
            onChange={(e) => setSelectedShowId(Number(e.target.value))}
            className="w-full border rounded px-3 py-2"
          >
            <option value="">Select a date and time</option>
            {movieShows.map((show) => (
              <option key={show.id} value={show.id}>
                {new Date(show.startTime).toLocaleDateString()} -{" "}
                {new Date(show.startTime).toLocaleTimeString([], {
                  hour: "2-digit",
                  minute: "2-digit",
                })}
              </option>
            ))}
          </select>
        </div>
      )}

      {seats.length > 0 && (
        <>
          <h3 className="text-2xl font-bold mb-4">Select Your Seats</h3>
          <div className="grid grid-cols-5 gap-4">
            {seats.map((seat) => {
              const isSelected = selectedSeats.includes(seat.seatId);
              const seatIcon = seat.seatType === "VIP" ? "🛋️" : "💺";

              return (
                <button
                  key={seat.seatId}
                  onClick={() => seat.isAvailable && toggleSeatSelection(seat.seatId)}
                  disabled={!seat.isAvailable}
                  className={`flex flex-col items-center justify-center p-2 rounded border text-sm font-bold ${
                    !seat.isAvailable
                      ? "bg-gray-400 cursor-not-allowed"
                      : isSelected
                      ? "bg-green-500 text-white"
                      : seat.seatType === "VIP"
                      ? "bg-yellow-500 text-white"
                      : "bg-blue-500 text-white"
                  }`}
                >
                  <span className="text-2xl">{seatIcon}</span>
                  <span className="text-xs">{seat.seatNumber}</span>
                </button>
              );
            })}
          </div>

          {selectedSeats.length > 0 && !reservationQuote && (
            <div className="mt-6">
              <button
                onClick={handleCreateReservationQuote}
                className="bg-green-600 hover:bg-green-700 text-white font-bold py-2 px-6 rounded"
              >
                Create Reservation
              </button>
            </div>
          )}
        </>
      )}

      {reservationQuote && (
        <div className="mt-10 p-6 border rounded bg-gray-100 shadow-md">
          <h3 className="text-2xl font-bold mb-4">Reservation Summary</h3>
          <p><strong>Movie:</strong> {reservationQuote.movieTitle}</p>
          <p><strong>Hall:</strong> {reservationQuote.cinemaHallName}</p>
          <p><strong>Start Time:</strong> {new Date(reservationQuote.startTime).toLocaleString()}</p>
          <div className="mt-4">
            <h4 className="font-bold mb-2">Seats:</h4>
            <ul className="list-disc list-inside">
              {reservationQuote.seatPrices.map(seat => (
                <li key={seat.seatId}>
                  {seat.seatNumber} ({seat.seatType}) - €{seat.price.toFixed(2)}
                </li>
              ))}
            </ul>
          </div>
          <div className="mt-6 text-3xl font-bold text-green-700">
            Total Price: €{reservationQuote.totalPrice.toFixed(2)}
          </div>
          <button
            onClick={handleProceedToPayment}
            className="mt-6 bg-blue-600 hover:bg-blue-700 text-white font-bold py-3 px-8 rounded"
          >
            Proceed to Payment
          </button>
        </div>
      )}
    </div>
  );
};

export default ReservationPage;
