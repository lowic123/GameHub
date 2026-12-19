import type { Game } from "../App.tsx";

export function getGameCards(games: Game[]) {
  return (
    <div
      style={{
        display: "grid",
        gridTemplateColumns: "repeat(auto-fill, minmax(160px, 1fr))",
        gap: "16px",
        padding: "16px",
      }}
    >
      {games.map((game) => (
        <div
          key={game.id}
          style={{ cursor: "pointer" }}
          onClick={() =>
            (window as any).external.sendMessage(
              JSON.stringify({ type: "launchGame", launchUri: game.launchUri }),
            )
          }
        >
          <button
            onClick={(e) => {
              e.stopPropagation();
              (window as any).external.sendMessage(
                JSON.stringify({ type: "toggleFavorite", id: game.id }),
              );
            }}
          >
            {game.isFavorite ? "★" : "☆"}
          </button>
          {game.coverImageUrl ? (
            <img
              src={game.coverImageUrl}
              alt={game.title}
              style={{ width: "100%", borderRadius: "8px" }}
            />
          ) : (
            <div
              style={{
                width: "100%",
                height: "100%",
                borderRadius: "8px",
                border: "1px solid #ccc",
              }}
            >
              {game.title}
            </div>
          )}
        </div>
      ))}
    </div>
  );
}
