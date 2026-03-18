import { apiGet } from "./client";
import { getToken } from "../auth/token";


export type Country = {
    id: number;
    name: string;
    code: string;
    region: string;
    population: number;
    gdp: number;
    readinessScore: number;
    riskLevel: string;
    status: string;
    notes?: string; //can be null
};

const API_BASE_URL =
    import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7154";

// ------------------------------------Getter ----------------------------------
// GET request for all stored countries from api
export function getCountries() {
    return apiGet<Country[]>("/api/Countries");
}

// GET request for a single country by ISO code 
export function getCountryByCode(code: string) {
    const cleaned = code.trim().toUpperCase();
    return apiGet<Country>(`/api/Countries/${cleaned}`);
}
// ---------------------- Dataset/Record Update -------------------------

//typing all the attributes that can be updated
export type UpdateCountryRequest = {
    readinessScore: number;
    riskLevel: string;
    status: string;
    notes: string;
};

// PUT request Country updating
export async function updateCountry(code: string, payload: UpdateCountryRequest) {
    const cleaned = code.trim().toUpperCase();
    const token = getToken();

    // hardcoded to port backend is configured for.
    const res = await fetch(`${API_BASE_URL}/api/Countries/${cleaned}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
        body: JSON.stringify(payload),
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<Country>;
}

// -------------------------- Country Record Delete -----------------------------------
// DELETE request to remove a Country
export async function deleteCountry(code: string) {
    const cleaned = code.trim().toUpperCase();
    const token = getToken();

    const res = await fetch(`${API_BASE_URL}/api/Countries/${cleaned}`, {
        method: "DELETE",
        headers: {
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }
}
// -------------------------- Country Record Create ----------------------------------
export type CreateCountryRequest = {
    code: string;
    name: string;
    region: string;
    population: number;
    gdp: number;
    readinessScore: number;
    riskLevel: string;
    status: string;
    notes: string;
};

// CREATE/POST Adds a country record to the db
export async function createCountry(payload: CreateCountryRequest) {
    const token = getToken();

    const res = await fetch(`${API_BASE_URL}/api/Countries`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            ...(token ? { Authorization: `Bearer ${token}` } : {}),
        },
        body: JSON.stringify(payload),
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<Country>;
}