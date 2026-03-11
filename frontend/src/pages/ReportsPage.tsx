import { useEffect, useState } from "react";
import {
    Box, Button,Card,
    CardContent, Container,
    Stack,Table, TableBody,
    TableCell,TableHead,
    TableRow,Typography,
} from "@mui/material";
import {
    getHighRiskMarketsReport,
    getMarketReadinessReport,
    type HighRiskMarketsReportRow,
    type MarketReadinessReportRow,
    type ReportResult,
} from "../api/reports";

type ReportMode = "market-readiness" | "high-risk";

export default function ReportsPage() {
    const [mode, setMode] = useState<ReportMode>("market-readiness");
    const [marketReport, setMarketReport] = useState<ReportResult<MarketReadinessReportRow> | null>(null);
    const [highRiskReport, setHighRiskReport] = useState<ReportResult<HighRiskMarketsReportRow> | null>(null);
    const [error, setError] = useState("");

    useEffect(() => {
        if (mode === "market-readiness") {
            getMarketReadinessReport()
                .then((data) => {
                    setMarketReport(data);
                    setError("");
                })
                .catch((e) => setError(String(e)));
        } else {
            getHighRiskMarketsReport()
                .then((data) => {
                    setHighRiskReport(data);
                    setError("");
                })
                .catch((e) => setError(String(e)));
        }
    }, [mode]);


    const activeTitle =
        mode === "market-readiness" ? marketReport?.title : highRiskReport?.title;

    const activeTimestamp =
        mode === "market-readiness"
            ? marketReport?.generatedAtUtc
            : highRiskReport?.generatedAtUtc;

    return (
        <Box sx={{ minHeight: "100vh", bgcolor: "background.default", py: 4 }}>
            <Container maxWidth="lg">
                <Stack spacing={2}>
                    <Typography variant="h4">Reports</Typography>
                    <Typography variant="body2" color="text.secondary">
                        Generate and review market analysis reports produced by the backend report generator layer.
                    </Typography>

                    <Stack direction="row" spacing={2}>
                        <Button
                            variant={mode === "market-readiness" ? "contained" : "outlined"}
                            onClick={() => setMode("market-readiness")}
                        >
                            Market Readiness
                        </Button>
                        <Button
                            variant={mode === "high-risk" ? "contained" : "outlined"}
                            onClick={() => setMode("high-risk")}
                        >
                            High Risk Markets
                        </Button>
                    </Stack>

                    <Card variant="outlined">
                        <CardContent>
                            <Typography variant="h6">{activeTitle ?? "Report"}</Typography>
                            <Typography variant="body2" color="text.secondary">
                                Generated at: {activeTimestamp ? new Date(activeTimestamp).toLocaleString() : "—"}
                            </Typography>

                            {error && (
                                <Typography color="error" sx={{ mt: 2, whiteSpace: "pre-wrap" }}>
                                    {error}
                                </Typography>
                            )}

                            {!error && mode === "market-readiness" && marketReport && (
                                <Table sx={{ mt: 2 }}>
                                    <TableHead>
                                        <TableRow>
                                            <TableCell>Code</TableCell>
                                            <TableCell>Name</TableCell>
                                            <TableCell>Region</TableCell>
                                            <TableCell>Readiness</TableCell>
                                            <TableCell>Risk</TableCell>
                                            <TableCell>Status</TableCell>
                                            <TableCell>Last Reviewed</TableCell>
                                        </TableRow>
                                    </TableHead>
                                    <TableBody>
                                        {marketReport.rows.map((row) => (
                                            <TableRow key={row.code}>
                                                <TableCell>{row.code}</TableCell>
                                                <TableCell>{row.name}</TableCell>
                                                <TableCell>{row.region}</TableCell>
                                                <TableCell>{row.readinessScore}</TableCell>
                                                <TableCell>{row.riskLevel}</TableCell>
                                                <TableCell>{row.status}</TableCell>
                                                <TableCell>{new Date(row.lastReviewedUtc).toLocaleString()}</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                            )}

                            {!error && mode === "high-risk" && highRiskReport && (
                                <Table sx={{ mt: 2 }}>
                                    <TableHead>
                                        <TableRow>
                                            <TableCell>Code</TableCell>
                                            <TableCell>Name</TableCell>
                                            <TableCell>Region</TableCell>
                                            <TableCell>Risk</TableCell>
                                            <TableCell>Status</TableCell>
                                            <TableCell>Notes</TableCell>
                                            <TableCell>Last Reviewed</TableCell>
                                        </TableRow>
                                    </TableHead>
                                    <TableBody>
                                        {highRiskReport.rows.map((row) => (
                                            <TableRow key={row.code}>
                                                <TableCell>{row.code}</TableCell>
                                                <TableCell>{row.name}</TableCell>
                                                <TableCell>{row.region}</TableCell>
                                                <TableCell>{row.riskLevel}</TableCell>
                                                <TableCell>{row.status}</TableCell>
                                                <TableCell>{row.notes}</TableCell>
                                                <TableCell>{new Date(row.lastReviewedUtc).toLocaleString()}</TableCell>
                                            </TableRow>
                                        ))}
                                    </TableBody>
                                </Table>
                            )}
                        </CardContent>
                    </Card>
                </Stack>
            </Container>
        </Box>
    );
}