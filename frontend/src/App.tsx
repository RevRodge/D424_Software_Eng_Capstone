import { useEffect, useState } from "react";
import {
    getCountries, getCountryByCode, updateCountry, deleteCountry,
    type Country, type UpdateCountryRequest
} from "./api/countries";
import WorldMap from "./components/WorldMap";
import { ApiError } from "./api/client";
// mui imports for a dashboard-style layout
import PublicIcon from "@mui/icons-material/Public";
import {
    AppBar, Box, Card, CardContent,
    Container, Grid, Toolbar, Typography,
    Button, Chip, Stack,
    TextField, MenuItem
} from "@mui/material";
import { clearToken, isLoggedIn } from "./auth/token";

export default function App() {
    const [countries, setCountries] = useState<Country[]>([]);
    const [error, setError] = useState("");

    const [editReadinessScore, setEditReadinessScore] = useState<number>(0);
    const [editRiskLevel, setEditRiskLevel] = useState("Low");
    const [editStatus, setEditStatus] = useState("Researching");
    const [editNotes, setEditNotes] = useState("");
    const [saveMessage, setSaveMessage] = useState("");

    const [searchCode, setSearchCode] = useState(""); //input val for manual lookup, also set by clicking on map
    const [selectedCountry, setSelectedCountry] = useState<Country | null>(null); //active country in profile panel
    const [selectedCode, setSelectedCode] = useState<string>(""); //highlight selected country on map

    const [regionFilter, setRegionFilter] = useState<string>("All"); //
    const [sortBy, setSortBy] = useState<string>("readiness");

    const [loading, setLoading] = useState(false);


    //quick nav list of top countries sorted by readiness score, derived from db data 
    const topMarkets = [...countries]
        .sort((a, b) => (b.readinessScore ?? 0) - (a.readinessScore ?? 0))
        .slice(0, 8);

    const filteredCountries = countries.filter((c) => {
        if (regionFilter === "All") return true;
        return c.region === regionFilter;
    });
    //sorts countries in list based on selecting one of several params
    const sortedCountries = [...filteredCountries].sort((a, b) => {
        switch (sortBy) {
            case "gdp":
                return b.gdp - a.gdp;
            case "population":
                return b.population - a.population;
            case "name":
                return a.name.localeCompare(b.name);
            default:
                return (b.readinessScore ?? 0) - (a.readinessScore ?? 0);
        }
    });
    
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
        setLoading(true);

        try {
            const result = await getCountryByCode(code);
            applySelectedCountry(result);
            setError("");
        } catch (err) {
            applySelectedCountry(null);
            // a 404 here means the country code was valid, but that it doesn't have data in the db
            if (err instanceof ApiError && err.status === 404) {
                setError(`Ah dang, no data in the database for "${code}" yet.`);
            } else {
                setError(String(err));
            }

        } finally {
            setLoading(false);
        }
    }
   
    // Update request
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
            applySelectedCountry(updated);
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

    //helper to apply country state on load
    function applySelectedCountry(country: Country | null) {
        setSelectedCountry(country);

        if (!country) return;

        setEditReadinessScore(country.readinessScore ?? 0);
        setEditRiskLevel(country.riskLevel ?? "Low");
        setEditStatus(country.status ?? "Researching");
        setEditNotes(country.notes ?? "");
    }

    // delete request
    async function handleDeleteCountry() {
        if (!selectedCountry) return;

        const code = selectedCountry.code;

        try {
            await deleteCountry(code);

            setCountries((prev) => prev.filter((c) => c.code !== code));
            setSearchCode("");
            setSelectedCode("");
            applySelectedCountry(null);
            setSaveMessage(`Deleted ${code}.`);
            setError("");
        } catch (err) {
            setSaveMessage("");
            setError(String(err));
        }
    }
    function handleLogout() {
        clearToken();
        window.location.href = "/";
    }



//-----------------------------------------------------User Interface--------------------------------------------
    //on page load, fetches seeded data from backend
    useEffect(() => {
        getCountries()
            .then(setCountries)
            .catch((e) => setError(String(e)));
    }, []);

    return (
        <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
            <AppBar position="sticky" elevation={0}>
                <Toolbar>
                    <PublicIcon sx={{ mr: 1 }} />
                    <Typography variant="h6" sx={{ flexGrow: 1 }}>
                        Global Market Expansion Dashboard
                    </Typography>

                    <Stack direction="row" spacing={1} alignItems="center">
                        {isLoggedIn() && (
                            <Typography variant="body2" sx={{ opacity: 0.85 }}>
                                Authenticated
                            </Typography>
                        )}
                        {!isLoggedIn() ? (
                            <Button
                                color="inherit"
                                variant="outlined"
                                onClick={() => window.open("/login", "_blank")}
                                sx={{ borderColor: "rgba(255,255,255,0.5)", color: "white" }}
                            >
                                Log In
                            </Button>
                        ) : (
                            <Button
                                color="inherit"
                                variant="outlined"
                                onClick={handleLogout}
                                sx={{ borderColor: "rgba(255,255,255,0.5)", color: "white" }}
                            >
                                Log Out
                            </Button>
                        )}

                        <Typography variant="body2">D424 Capstone</Typography>
                    </Stack>
                </Toolbar>
            </AppBar>

            <Container sx={{ py: 3 }}>
                <Grid container spacing={2}>
                    {/* Left column */}
                    <Grid size={{ xs: 12, md: 7 }}>
                        <Card elevation={2}>
                            <CardContent>
                                <Box sx={{ mb: 2 }}>
                                    <Typography variant="h5" sx={{ mb: 2, fontWeight: 600 }}>
                                        Interactive Map
                                    </Typography>
                                    <WorldMap selectedCode={selectedCode} onSelectCode={handleMapSelect} />

                                    <Stack
                                        direction="row"
                                        spacing={2}
                                        useFlexGap
                                        flexWrap="wrap"
                                        alignItems="center"
                                        sx={{ mt: 2, mb: 2 }}
                                    >
                                        <Button
                                            variant="outlined"
                                            onClick={() => window.open("/create", "_blank")}
                                        >
                                            Create Country
                                        </Button>

                                        <Button
                                            variant="outlined"
                                            onClick={() => window.open("/reports", "_blank")}
                                        >
                                            View Reports
                                        </Button>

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

                                        {loading && (
                                            <Typography variant="body2" color="text.secondary" sx={{ mt: 1 }}>
                                                Loading...
                                            </Typography>
                                        )}

                                    </Stack>

                                    {selectedCountry && (
                                        <Box sx={{ mt: 1.5, mb: 3 }}>
                                            <Typography variant="h6">{selectedCountry.name}</Typography>
                                            <Typography variant="body2">
                                                Region: {selectedCountry.region}
                                            </Typography>
                                            <Typography variant="body2">
                                                Population: {selectedCountry.population.toLocaleString()}
                                            </Typography>
                                            <Typography variant="body2">
                                                GDP: ${selectedCountry.gdp.toLocaleString()}
                                            </Typography>
                                        </Box>
                                    )}

                                    <Stack
                                        direction="row"
                                        spacing={2}
                                        useFlexGap
                                        flexWrap="wrap"
                                        sx={{ mt: 1, mb: 2 }}
                                    >
                                        <Typography variant="subtitle1" sx={{ mb: 1, fontWeight: 600 }}>
                                            Browse Countries
                                        </Typography>

                                        <TextField
                                            select
                                            label="Region"
                                            size="small"
                                            value={regionFilter}
                                            onChange={(e) => setRegionFilter(e.target.value)}
                                        >
                                            <MenuItem value="All">All</MenuItem>
                                            <MenuItem value="North America">North America</MenuItem>
                                            <MenuItem value="Europe">Europe</MenuItem>
                                            <MenuItem value="Asia">Asia</MenuItem>
                                            <MenuItem value="South America">South America</MenuItem>
                                        </TextField>

                                        <TextField
                                            select
                                            label="Sort By"
                                            size="small"
                                            value={sortBy}
                                            onChange={(e) => setSortBy(e.target.value)}
                                        >
                                            <MenuItem value="readiness">Readiness</MenuItem>
                                            <MenuItem value="gdp">GDP</MenuItem>
                                            <MenuItem value="population">Population</MenuItem>
                                            <MenuItem value="name">Name</MenuItem>
                                        </TextField>

                                    </Stack>

                                    {error && (
                                        <Typography color="error" sx={{ mt: 2, whiteSpace: "pre-wrap" }}>
                                            {error}
                                        </Typography>
                                    )}

                                    <Typography variant="h5" sx={{ mt: 2, mb: 2, fontWeight: 600 }}>
                                        Countries
                                    </Typography>
                                    <Box component="ul" sx={{ pl: 3, m: 0 }}>
                                        {sortedCountries.map((c) => (
                                            <Box component="li" key={c.id} sx={{ mb: 0.75 }}>
                                                {c.name} ({c.code}) — {c.region}
                                            </Box>
                                        ))}
                                    </Box>
                                </Box>
                            </CardContent>
                        </Card>
                    </Grid>
                    {/* Right Column */}
                    <Grid size={{ xs: 12, md: 5 }}>
                        <Stack spacing={2}>
                            {/* Country Profile */}
                            <Card elevation={2}>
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
                                                    slotProps={{
                                                        htmlInput: { min: 0, max: 100 }
                                                    }}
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

                                                <Stack spacing={1.5} sx={{ pt: 1 }}>
                                                    <Button
                                                        variant="contained"
                                                        onClick={handleSaveCountry}
                                                        disabled={!isLoggedIn()}
                                                        title={!isLoggedIn() ? "Login required" : ""}
                                                    >
                                                        Save Changes
                                                    </Button>

                                                    <Button
                                                        color="error"
                                                        variant="outlined"
                                                        onClick={handleDeleteCountry}
                                                        disabled={!isLoggedIn()}
                                                        title={!isLoggedIn() ? "Login required" : ""}
                                                    >
                                                        Delete Country
                                                    </Button>
                                                </Stack>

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
                            <Card elevation={2}>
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
                                                <Typography variant="body2">
                                                    {c.name} ({c.code})
                                                </Typography>
                                                <Typography variant="body2" sx={{ fontWeight: 600 }}>
                                                    {c.readinessScore}
                                                </Typography>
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