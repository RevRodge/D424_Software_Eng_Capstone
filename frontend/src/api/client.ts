export const API_BASE_URL = "https://localhost:7154";

export async function apiGet<T>(path: string): Promise<T> {
    const res = await fetch(`${API_BASE_URL}${path}`);

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<T>;
}