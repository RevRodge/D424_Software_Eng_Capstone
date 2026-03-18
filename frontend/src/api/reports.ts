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

export const API_BASE_URL =
    import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7154";

async function getReport<T>(path: string): Promise<ReportResult<T>> {
    const res = await fetch(`${API_BASE_URL}${path}`);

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