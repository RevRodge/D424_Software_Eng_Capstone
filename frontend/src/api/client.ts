export const API_BASE_URL =
    import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7154";

// handles api errors ie., Country not in DB
export class ApiError extends Error {
    status: number;
    body: string;

    constructor(status: number, statusText: string, body: string) {
        super(`${status} ${statusText}`);
        this.status = status;
        this.body = body;
    }
}

export async function apiGet<T>(path: string): Promise<T> {
    const res = await fetch(`${API_BASE_URL}${path}`);

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new ApiError(res.status, res.statusText, text);
    }

    return res.json() as Promise<T>;
}