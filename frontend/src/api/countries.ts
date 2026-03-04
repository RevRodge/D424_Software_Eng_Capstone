import { apiGet } from "./client";

export type Country = {
    id: number;
    name: string;
    code: string;
    region: string;
    population: number;
    gdp: number;
};

// fetches country by name
export function getCountries() {
    return apiGet<Country[]>("/api/Countries");
}

// fetches country by code 
export function getCountryByCode(code: string) {
    const cleaned = code.trim().toUpperCase();
    return apiGet<Country>(`/api/Countries/${cleaned}`);
}