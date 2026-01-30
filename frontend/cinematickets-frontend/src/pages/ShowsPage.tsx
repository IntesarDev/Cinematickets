import { useEffect, useState } from "react";
import ShowCard from "../components/ShowCard";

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

const ShowsPage: React.FC = () => {
  const [shows, setShows] = useState<MovieShow[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    (async () => {
      try {
        const res = await fetch("/api/movieshows"); // بدون توكن

        if (!res.ok) throw new Error(`Failed to load shows (${res.status})`);

        const data = await res.json();
        setShows(data);
      } catch (err: any) {
        console.error(err);
        setError(err.message || "Unknown error");
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  if (loading) return <p className="text-center mt-8">Loading shows…</p>;
  if (error) return <p className="text-center mt-8 text-red-600">Error: {error}</p>;

  return (
    <div className="grid gap-6 grid-cols-1 md:grid-cols-2 lg:grid-cols-3 p-4">
      {shows.map(show => <ShowCard key={show.id} show={show} />)}
    </div>
  );
};

export default ShowsPage;
