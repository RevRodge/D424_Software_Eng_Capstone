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

    // hardcoded to port backend is configured for.
    const res = await fetch(`https://localhost:7154/api/Countries/${cleaned}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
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

    const res = await fetch(`https://localhost:7154/api/Countries/${cleaned}`, {
        method: "DELETE",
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
    const res = await fetch("https://localhost:7154/api/Countries", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(payload),
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<Country>;
}

// ---------------------------------- Report Generation -------------------------------------
export type MarketReadinessReportRow = {
    code: string;
    name: string;
    region: string;
    readinessScore: number;
    riskLevel: string;
    status: string;
    lastReviewedUtc: string;
};

export type HighRiskMarketsReportRow = {
    code: string;
    name: string;
    region: string;
    riskLevel: string;
    status: string;
    notes: string;
    lastReviewedUtc: string;
};

export type ReportResult<T> = {
    title: string;
    generatedAtUtc: string;
    rows: T[];
};

async function getReport<T>(path: string): Promise<ReportResult<T>> {
    const res = await fetch(`https://localhost:7154${path}`);

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`${res.status} ${res.statusText}${text ? `\n${text}` : ""}`);
    }

    return res.json() as Promise<ReportResult<T>>;
}

export function getMarketReadinessReport() {
    return getReport<MarketReadinessReportRow>("/api/Reports/market-readiness");
}

export function getHighRiskMarketsReport() {
    return getReport<HighRiskMarketsReportRow>("/api/Reports/high-risk");
}