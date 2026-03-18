export type LoginRequest = {
    username: string;
    password: string;
};

export type LoginResponse = {
    token: string;
};

export const API_BASE_URL =
    import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7154";

//Sends login request to backend and returns JWT
export async function login(request: LoginRequest): Promise<LoginResponse> {

    const res = await fetch(`${API_BASE_URL}/api/Auth/login`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(request)
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<LoginResponse>;
}
