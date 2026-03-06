import { useEffect, useState } from "react";
import { getCountries, getCountryByCode, type Country } from "./api/countries";
import WorldMap from "./components/WorldMap";
import { ApiError } from "./api/client";
// mui imports for a dashboard-style layout
import PublicIcon from "@mui/icons-material/Public";
import {
    AppBar, Box, Card, CardContent,
    Container, Grid, Toolbar, Typography,
    Button, Chip, Divider, Stack,
    TextField
} from "@mui/material";

//helper funcs
//maps "risk level" values to pre-existing mui chip colors
function riskColor(risk: string): "success" | "warning" | "error" | "default" {
    const r = (risk ?? "").toLowerCase();
    if (r === "low") return "success";
    if (r === "medium") return "warning";
    if (r === "high") return "error";
    return "default";
}
// fills or outlines mui chip if the status for the selected country was either approved or shortlisted
function statusVariant(status: string): "filled" | "outlined" {
    const s = (status ?? "").toLowerCase();
    return s === "approved" || s === "shortlisted" ? "filled" : "outlined";
}

export default function App() {
    const [countries, setCountries] = useState<Country[]>([]);
    const [error, setError] = useState("");

    //input val for manual lookup, also set by clicking on map
    const [searchCode, setSearchCode] = useState("");
    //active country in profile panel
    const [selectedCountry, setSelectedCountry] = useState<Country | null>(null);
    //highlight selected country on map
    const [selectedCode, setSelectedCode] = useState<string>("");

    // TODO: potentially swap below to useMemo
    //quick nav list of top countries sorted by readiness score, derived from db data 
    const topMarkets = [...countries]
        .sort((a, b) => (b.readinessScore ?? 0) - (a.readinessScore ?? 0))
        .slice(0, 8);

    //on pgae load, fetches seeded data from backend
    useEffect(() => {
        getCountries()
            .then(setCountries)
            .catch((e) => setError(String(e)));
    }, []);

    // TODO: add single function for bringing up details on-click instead of by code

    // TODO: combine handleLookup & handleMapSelect into a single function for better error handling and UI sync.
    // manual country lookup function from input box
    async function handleLookup() {
        try {
            const result = await getCountryByCode(searchCode);
            setSelectedCountry(result);
        } catch (err) {
            setError(String(err));
        }
    }
    // country lookup from map click event
    async function handleMapSelect(code: string) {
        setSearchCode(code);
        setSelectedCode(code);
        try {
            const result = await getCountryByCode(code);
            setSelectedCountry(result);
            setError("");
        } catch (err) {
            setSelectedCountry(null);
            // a 404 here means the country code was valid, but that it doesn't have data in the db
            if (err instanceof ApiError && err.status === 404) {
                setError(`Ah dang, no data in the database for "${code}" yet.`);
            } else {
                setError(String(err));
            }
            
        }
    }

    return (
        <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
            <AppBar position="sticky" elevation={0}>
                <Toolbar>
                    <PublicIcon sx={{ mr: 1 }} />
                    <Typography variant="h6" sx={{ flexGrow: 1 }}>
                        Global Market Expansion Dashboard
                    </Typography>
                    <Typography variant="body2">D424 Capstone</Typography>
                </Toolbar>
            </AppBar>

            <Container sx={{ py: 3 }}>
                <Grid container spacing={2}>
                    {/* Left column */}
                    <Grid size={{ xs: 12, md: 7 }}>
                        <Card variant="outlined">
                            <CardContent>
                                <Box sx={{ mb: 2 }}>
                                    <h2>Interactive Map</h2>
                                    <WorldMap selectedCode={selectedCode} onSelectCode={handleMapSelect} />

                                    <Stack direction="row" spacing={2} sx={{ mt: 1, mb: 2 }}>
                                        <TextField
                                            label="Country Code"
                                            placeholder="US"
                                            value={searchCode}
                                            onChange={(e) => setSearchCode(e.target.value)}
                                            size="small"
                                        />
                                        <Button variant="contained" onClick={handleLookup}>
                                            Lookup
                                        </Button>
                                    </Stack>

                                    {selectedCountry && (
                                        <div style={{ marginTop: 10 }}>
                                            <strong>{selectedCountry.name}</strong>
                                            <br />
                                            Region: {selectedCountry.region}
                                            <br />
                                            Population: {selectedCountry.population.toLocaleString()}
                                            <br />
                                            GDP: ${selectedCountry.gdp.toLocaleString()}
                                        </div>
                                    )}

                                    {error && (
                                        <pre style={{ color: "crimson", whiteSpace: "pre-wrap" }}>{error}</pre>
                                    )}

                                    <h2>Countries</h2>
                                    <ul>
                                        {countries.map((c) => (
                                            <li key={c.id}>
                                                {c.name} ({c.code}) — {c.region}
                                            </li>
                                        ))}
                                    </ul>
                                </Box>
                            </CardContent>
                        </Card>
                    </Grid>
                    {/* Right Column */}
                    <Grid size={{ xs: 12, md: 5 }}>
                        <Stack spacing={2}>
                            {/* Country Profile */}
                            <Card variant="outlined">
                                <CardContent>
                                    <Typography variant="h6">Country Profile</Typography>
                                    <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
                                        Readiness scoring and workflow status for expansion planning.
                                    </Typography>

                                    {!selectedCountry ? (
                                        <Typography variant="body2">
                                            Select a country on the map or search by code to view details.
                                        </Typography>
                                    ) : (
                                        <Stack spacing={1.25}>
                                            <Stack direction="row" spacing={1} alignItems="center" flexWrap="wrap" useFlexGap>
                                                <Typography variant="h5">{selectedCountry.name}</Typography>
                                                <Chip label={selectedCountry.code} variant="outlined" />
                                            </Stack>

                                            <Typography variant="body2" color="text.secondary">
                                                Region: <strong>{selectedCountry.region}</strong>
                                            </Typography>

                                            <Stack direction="row" spacing={1} flexWrap="wrap" useFlexGap>
                                                <Chip
                                                    label={`Readiness: ${selectedCountry.readinessScore}/100`}
                                                    color="primary"
                                                    variant="filled"
                                                />
                                                <Chip
                                                    label={`Risk: ${selectedCountry.riskLevel}`}
                                                    color={riskColor(selectedCountry.riskLevel)}
                                                    variant="outlined"
                                                />
                                                <Chip
                                                    label={`Status: ${selectedCountry.status}`}
                                                    variant={statusVariant(selectedCountry.status)}
                                                />
                                            </Stack>

                                            <Divider sx={{ my: 1 }} />

                                            <Typography variant="body2">
                                                Population: <strong>{selectedCountry.population.toLocaleString()}</strong>
                                            </Typography>
                                            <Typography variant="body2">
                                                GDP: <strong>${selectedCountry.gdp.toLocaleString()}</strong>
                                            </Typography>

                                            <Divider sx={{ my: 1 }} />

                                            <Typography variant="subtitle2">Notes</Typography>
                                            <Typography variant="body2" color="text.secondary" sx={{ whiteSpace: "pre-wrap" }}>
                                                {selectedCountry.notes?.trim() ? selectedCountry.notes : "No notes added yet."}
                                            </Typography>
                                        </Stack>
                                    )}
                                </CardContent>
                            </Card>

                            {/* Top Markets */}
                            <Card variant="outlined">
                                <CardContent>
                                    <Typography variant="h6">Top Markets</Typography>
                                    <Typography variant="body2" color="text.secondary" sx={{ mb: 1.5 }}>
                                        Quick selection (highest readiness scores).
                                    </Typography>

                                    <Stack spacing={1}>
                                        {topMarkets.map((c) => (
                                            <Button
                                                key={c.id}
                                                variant={c.code === selectedCode ? "contained" : "outlined"}
                                                onClick={() => {
                                                    // TODO: modfy to support one-click from list to show details
                                                    setSearchCode(c.code);
                                                }}
                                                sx={{ justifyContent: "space-between" }}
                                            >
                                                <span>
                                                    {c.name} ({c.code})
                                                </span>
                                                <span>{c.readinessScore}</span>
                                            </Button>
                                        ))}
                                    </Stack>

                                    <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1.5 }}>
                                        Tip: click a market to populate the lookup box, then click Lookup.
                                    </Typography>
                                </CardContent>
                            </Card>
                        </Stack>
                    </Grid>               
                </Grid>
            </Container>
        </Box>
    );
}