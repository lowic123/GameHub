import { useEffect, useState } from 'react'
import { getGameCards as getGameCards } from './components/GameCard.tsx'

export interface Game {
  id: string;
  title: string;
  launcher: string;
  installPath: string;
  coverImageUrl: string;
  launchUri: string;
}

export default function App() {
  const [games, setGames] = useState<Game[]>([]);

  useEffect(() => {
    (window as any).external.receiveMessage((raw: string) => {
      const msg = JSON.parse(raw);
      if(msg.type === "games") 
          setGames(msg.payload);
    });
    (window as any).external.sendMessage(JSON.stringify({type: "getGames"}));
  }, []);

  return (
    <div>
      {getGameCards(games)}
    </div>
  );

  
}

