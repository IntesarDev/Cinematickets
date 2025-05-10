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
  const hours = Math.floor(show.durationInMinutes / 60);
  const minutes = show.durationInMinutes % 60;

  const hasShowInfo = show.startTime && show.endTime;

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
          <p className="text-gray-500 text-sm">
            <span className="font-medium">Duration:</span>{" "}
            {hours > 0 ? `${hours}h ` : ""}
            {minutes}min
          </p>
        </div>

        <Link
          to={hasShowInfo ? `/reservation/movie/${show.id}` : "#"}
          onClick={(e) => {
            if (!hasShowInfo) {
              e.preventDefault();
              alert("This movie has no shows available currently.");
            }
          }}
          className="mt-4 bg-blue-600 hover:bg-blue-700 text-white text-center py-2 rounded-lg font-bold"
        >
          Check Availability
        </Link>
      </div>
    </div>
  );
};

export default ShowCard;
