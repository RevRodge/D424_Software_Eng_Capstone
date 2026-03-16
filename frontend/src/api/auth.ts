export type LoginRequest = {
    username: string;
    password: string;
};

export type LoginResponse = {
    token: string;
};

//Sends login request to backend and returns JWT
export async function login(request: LoginRequest): Promise<LoginResponse> {

    const res = await fetch("https://localhost:7154/api/Auth/login", {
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
