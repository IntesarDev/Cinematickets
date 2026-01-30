import { Link } from "react-router-dom";

interface MovieCardProps {
  id: string;
  title: string;
  durationInMinutes: number;
  posterUrl: string;
}

const MovieCard: React.FC<MovieCardProps> = ({ id, title, durationInMinutes, posterUrl }) => {
  // نحسب الساعات والدقائق هنا
  const hours = Math.floor(durationInMinutes / 60);
  const minutes = durationInMinutes % 60;

  return (
    <div className="border rounded-lg overflow-hidden shadow-lg flex flex-col">
      <img
        src={posterUrl}
        alt={title}
        className="h-48 w-full object-cover"
      />
      <div className="p-4 flex-1 flex flex-col justify-between">
        <div>
          <h3 className="text-xl font-semibold mb-2">{title}</h3>
          <p className="text-gray-500 text-sm mb-2">
            {hours > 0 ? `${hours}h ` : ""}
            {minutes}min
          </p>
        </div>
        <Link
          to={`/reservation/movie/${id}`}
          className="mt-4 bg-blue-600 hover:bg-blue-700 text-white text-center py-2 rounded-lg font-bold"
        >
          Check Availability
        </Link>
      </div>
    </div>
  );
};

export default MovieCard;
