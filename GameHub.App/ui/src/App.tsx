import { useEffect, useState } from "react";
import { getGameCards } from "./components/GameCard.tsx";
import { getDealCards } from "./components/DealCard.tsx";

export interface Game {
  id: string;
  title: string;
  launcher: string;
  installPath: string;
  coverImageUrl: string;
  launchUri: string;
  isFavorite: boolean;
}

export interface Deal {
  dealId: string;
  title: string;
  storeId: string;
  salePrice: string;
  normalPrice: string;
  savings: string;
  thumb: string;
  dealUrl: string;
}

export default function App() {
  const [games, setGames] = useState<Game[]>([]);
  const [deals, setDeals] = useState<Deal[]>([]);
  const [activeTab, setActiveTab] = useState<"library" | "deals">("library");
  const [search, setSearch] = useState("");

  useEffect(() => {
    (window as any).external.receiveMessage((raw: string) => {
      const msg = JSON.parse(raw);
      if (msg.type === "games") setGames(msg.payload);
      else if (msg.type === "deals") setDeals(msg.payload);
    });
    (window as any).external.sendMessage(JSON.stringify({ type: "getGames" }));
  }, []);

  return (
    <div>
      <div>
        <input
          placeholder="Search..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
      </div>
      <div>
        <button
          onClick={() => setActiveTab("library")}
          style={{
            backgroundColor: activeTab === "library" ? "#007bff" : "#f8f9fa",
          }}
        >
          Library
        </button>
        <button
          onClick={() => {
            setActiveTab("deals");
            if (deals.length === 0) {
              (window as any).external.sendMessage(
                JSON.stringify({ type: "getDeals" }),
              );
            }
          }}
          style={{
            backgroundColor: activeTab === "deals" ? "#007bff" : "#f8f9fa",
          }}
        >
          Deals
        </button>
      </div>
      {activeTab === "library" && (
        <div>
          {getGameCards(
            games.filter((game) =>
              game.title.toLowerCase().includes(search.toLowerCase()),
            ),
          )}
        </div>
      )}
      {activeTab === "deals" && (
        <div>
          {getDealCards(
            deals.filter((deal) =>
              deal.title.toLowerCase().includes(search.toLowerCase()),
            ),
          )}
        </div>
      )}
    </div>
  );
}
