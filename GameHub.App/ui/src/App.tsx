import { useEffect, useState } from 'react'

export default function App() {
  const [reply, setReply] = useState("");

  useEffect(() => {
    (window as any).external.receiveMessage((raw: string) => {
      const msg = JSON.parse(raw);
      if(msg.type === "pong" && msg.id === 1) 
          setReply(msg.payload);
    });
  }, []);

  return (
    <div>
      <button onClick={() => 
        (window as any).external.sendMessage(JSON.stringify({type: "ping"}))
      }>Ping C#</button>
      <pre>{JSON.stringify(reply, null, 2)}</pre>
    </div>
  );
}

