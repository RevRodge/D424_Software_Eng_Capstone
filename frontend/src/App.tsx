import { useEffect, useState } from "react";
import {
    getCountries, getCountryByCode, updateCountry,
    type Country, type UpdateCountryRequest
} from "./api/countries";
import WorldMap from "./components/WorldMap";
import { ApiError } from "./api/client";
// mui imports for a dashboard-style layout
import PublicIcon from "@mui/icons-material/Public";
import {
    AppBar, Box, Card, CardContent,
    Container, Grid, Toolbar, Typography,
    Button, Chip, Divider, Stack,
    TextField, MenuItem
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

    const [editReadinessScore, setEditReadinessScore] = useState<number>(0);
    const [editRiskLevel, setEditRiskLevel] = useState("Low");
    const [editStatus, setEditStatus] = useState("Researching");
    const [editNotes, setEditNotes] = useState("");
    const [saveMessage, setSaveMessage] = useState("");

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

    useEffect(() => {
        if (!selectedCountry) return;

        setEditReadinessScore(selectedCountry.readinessScore ?? 0);
        setEditRiskLevel(selectedCountry.riskLevel ?? "Low");
        setEditStatus(selectedCountry.status ?? "Researching");
        setEditNotes(selectedCountry.notes ?? "");
    }, [selectedCountry]);

    // triggered by manual country code lookup input
    async function handleLookup() {
        await loadCountry(searchCode);
    }
    // triggered when user clicks on the SVG
    async function handleMapSelect(code: string) {
        await loadCountry(code);
    }

    // country loading function used by manual lookups, map clicks, and Top Market selection
    // keeps sync between input box, map, profile panel, and error state
    async function loadCountry(code: string) { 
        const cleaned = code.trim().toUpperCase();
        if (!cleaned) return;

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

    async function handleSaveCountry() {
        if (!selectedCountry) return;

        const payload: UpdateCountryRequest = {
            readinessScore: editReadinessScore,
            riskLevel: editRiskLevel,
            status: editStatus,
            notes: editNotes,
        };

        try {
            const updated = await updateCountry(selectedCountry.code, payload);
            setSelectedCountry(updated);
            setCountries((prev) =>
                prev.map((c) => (c.code === updated.code ? updated : c))
            );
            setError("");
            setSaveMessage(`Saved changes for ${updated.code}.`);
        } catch (err) {
            setSaveMessage("");
            setError(String(err));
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
                                            <Stack spacing={1.5}>
                                                <Stack direction="row" spacing={1} alignItems="center" flexWrap="wrap" useFlexGap>
                                                    <Typography variant="h5">{selectedCountry.name}</Typography>
                                                    <Chip label={selectedCountry.code} variant="outlined" />
                                                </Stack>

                                                <Typography variant="body2" color="text.secondary">
                                                    Region: <strong>{selectedCountry.region}</strong>
                                                </Typography>

                                                <TextField
                                                    label="Readiness Score"
                                                    type="number"
                                                    value={editReadinessScore}
                                                    onChange={(e) => setEditReadinessScore(Number(e.target.value))}
                                                    inputProps={{ min: 0, max: 100 }}
                                                    size="small"
                                                />

                                                <TextField
                                                    select
                                                    label="Risk Level"
                                                    value={editRiskLevel}
                                                    onChange={(e) => setEditRiskLevel(e.target.value)}
                                                    size="small"
                                                >
                                                    <MenuItem value="Low">Low</MenuItem>
                                                    <MenuItem value="Medium">Medium</MenuItem>
                                                    <MenuItem value="High">High</MenuItem>
                                                </TextField>

                                                <TextField
                                                    select
                                                    label="Status"
                                                    value={editStatus}
                                                    onChange={(e) => setEditStatus(e.target.value)}
                                                    size="small"
                                                >
                                                    <MenuItem value="Researching">Researching</MenuItem>
                                                    <MenuItem value="Shortlisted">Shortlisted</MenuItem>
                                                    <MenuItem value="Approved">Approved</MenuItem>
                                                    <MenuItem value="OnHold">OnHold</MenuItem>
                                                </TextField>

                                                <Typography variant="body2">
                                                    Population: <strong>{selectedCountry.population.toLocaleString()}</strong>
                                                </Typography>
                                                <Typography variant="body2">
                                                    GDP: <strong>${selectedCountry.gdp.toLocaleString()}</strong>
                                                </Typography>

                                                <TextField
                                                    label="Notes"
                                                    value={editNotes}
                                                    onChange={(e) => setEditNotes(e.target.value)}
                                                    multiline
                                                    minRows={4}
                                                    fullWidth
                                                />

                                                <Button variant="contained" onClick={handleSaveCountry}>
                                                    Save Changes
                                                </Button>

                                                {saveMessage && (
                                                    <Typography variant="body2" color="success.main">
                                                        {saveMessage}
                                                    </Typography>
                                                )}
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
                                                    loadCountry(c.code);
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