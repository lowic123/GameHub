import type { Deal } from "../App.tsx";

export function getDealCards(deals: Deal[]) {
  return (
    <div
      style={{
        display: "grid",
        gridTemplateColumns: "repeat(auto-fill, minmax(160px, 1fr))",
        gap: "16px",
        padding: "16px",
      }}
    >
      {deals.map((deal) => (
        <div
          key={deal.dealId}
          style={{ cursor: "pointer" }}
          onClick={() =>
            (window as any).external.sendMessage(
              JSON.stringify({ type: "launchGame", launchUri: deal.dealUrl }),
            )
          }
        >
          {deal.thumb ? (
            <div>
              <img
                src={deal.thumb}
                alt={deal.title}
                style={{ width: "100%", borderRadius: "8px" }}
              />
              <p>
                ${deal.salePrice} <s>${deal.normalPrice}</s>
              </p>
            </div>
          ) : (
            <div
              style={{
                width: "100%",
                height: "100%",
                borderRadius: "8px",
                border: "1px solid #ccc",
              }}
            >
              {deal.title}
            </div>
          )}
        </div>
      ))}
    </div>
  );
}
