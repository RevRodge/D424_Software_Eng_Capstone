import { apiGet } from "./client";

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

// fetches all stored countries from api
export function getCountries() {
    return apiGet<Country[]>("/api/Countries");
}

// fetches single country by ISO code 
export function getCountryByCode(code: string) {
    const cleaned = code.trim().toUpperCase();
    return apiGet<Country>(`/api/Countries/${cleaned}`);
}