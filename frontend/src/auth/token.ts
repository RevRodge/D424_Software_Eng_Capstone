const TOKEN_KEY = "capstone_jwt";

// stores JWT token after successful login
export function saveToken(token: string) {
    localStorage.setItem(TOKEN_KEY, token);
}

// returns stored JWT token if logged in
export function getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
}

//removes stored JWT token
export function clearToken() {
    localStorage.removeItem(TOKEN_KEY);
}

// returns true if user currently has a stored token
export function isLoggedIn(): boolean {
    return !!getToken();
}

