import React from "react";
import { Link } from "react-router-dom";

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

interface ShowCardProps {
  show: MovieShow;
}

const ShowCard: React.FC<ShowCardProps> = ({ show }) => {
  const start = new Date(show.startTime).toLocaleString([], {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  });
  const end = new Date(show.endTime).toLocaleTimeString([], {
    hour: '2-digit',
    minute: '2-digit',
  });

  // نحسب الساعات والدقائق هنا
  const hours = Math.floor(show.durationInMinutes / 60);
  const minutes = show.durationInMinutes % 60;

  return (
    <div className="border rounded-lg overflow-hidden shadow-lg flex flex-col">
      <img
        src={show.posterUrl}
        alt={show.movieTitle}
        className="h-48 w-full object-cover"
      />
      <div className="p-4 flex-1 flex flex-col justify-between">
        <div>
          <h3 className="text-xl font-semibold mb-2">{show.movieTitle}</h3>
          <p className="text-gray-600 text-sm mb-2">{show.movieDescription}</p>
          <p className="text-gray-500 text-sm mb-1">
            <span className="font-medium">Hall:</span> {show.cinemaHallName}
          </p>
          <p className="text-gray-500 text-sm mb-1">
            <span className="font-medium">Time:</span> {start} – {end}
          </p>
          <p className="text-gray-500 text-sm">
            <span className="font-medium">Duration:</span>{" "}
            {hours > 0 ? `${hours}h ` : ""}
            {minutes}min
          </p>
        </div>
        <Link
          to={`/reservation/show/${show.id}`}
          className="mt-4 bg-blue-600 hover:bg-blue-700 text-white text-center py-2 rounded-lg font-bold"
        >
          Book Now
        </Link>
      </div>
    </div>
  );
};

export default ShowCard;
