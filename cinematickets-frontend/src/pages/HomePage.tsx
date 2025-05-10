import { useEffect, useState } from "react";
import MovieCard from "../components/MovieCard";

interface Movie {
  id: number;
  title: string;
  description: string;
  durationInMinutes: number;
  posterUrl: string;
}

const HomePage = () => {
  const [movies, setMovies] = useState<Movie[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchMovies = async () => {
      try {
        const response = await fetch("/api/movies");
        if (!response.ok) {
          throw new Error("Failed to fetch movies");
        }
        const data = await response.json();
        setMovies(data);
      } catch (err: any) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };

    fetchMovies();
  }, []);

  if (loading) {
    return <p className="text-center mt-8">Loading movies...</p>;
  }

  if (error) {
    return <p className="text-center text-red-500 mt-8">Error: {error}</p>;
  }

  return (
    <div className="max-w-7xl mx-auto p-4">
      {/* مقدمة تعريفية قبل عرض الأفلام */}
      <div className="text-center mb-10">
        <h1 className="text-4xl font-bold text-blue-700 mb-4">
          🎬 Now Showing in Our Cinema
        </h1>
        <p className="text-gray-600 text-lg">
          Check out the latest movies available for you. Book your seats now and enjoy!
        </p>
      </div>

      {/* عرض الأفلام */}
      <div className="grid gap-6 grid-cols-1 md:grid-cols-2 lg:grid-cols-3">
        {movies.map((movie) => (
          <MovieCard
            key={movie.id}
            id={movie.id.toString()}
            title={movie.title}
            durationInMinutes={movie.durationInMinutes}
            posterUrl={movie.posterUrl}
          />
        ))}
      </div>
    </div>
  );
  
};

export default HomePage;
