import { useState } from "react";
import {
    Box, Button,
    Card, CardContent,
    Container,
    MenuItem,
    Stack,
    TextField,
    Typography,
} from "@mui/material";
import { createCountry, type CreateCountryRequest } from "../api/countries";
import { isLoggedIn } from "../auth/token";


export default function CreateCountryPage() {
    const [form, setForm] = useState<CreateCountryRequest>({
        code: "",
        name: "",
        region: "",
        population: 0,
        gdp: 0,
        readinessScore: 0,
        riskLevel: "Low",
        status: "Researching",
        notes: "",
    });

    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    function updateField<K extends keyof CreateCountryRequest>(
        key: K,
        value: CreateCountryRequest[K]
    ) {
        setForm((prev) => ({ ...prev, [key]: value }));
    }

    async function handleSubmit() {
        try {
            const created = await createCountry({
                ...form,
                code: form.code.trim().toUpperCase(),
            });

            setSuccess(`Created country ${created.code} successfully.`);
            setError("");

            setForm({
                code: "",
                name: "",
                region: "",
                population: 0,
                gdp: 0,
                readinessScore: 0,
                riskLevel: "Low",
                status: "Researching",
                notes: "",
            });
        } catch (err) {
            setSuccess("");
            setError(String(err));
        }
    }

    return (
        <Box sx={{ minHeight: "100vh", bgcolor: "background.default", py: 4 }}>
            <Container maxWidth="sm">
                <Card variant="outlined">
                    <CardContent>
                        <Stack spacing={2}>
                            <Box>
                                <Typography variant="h5">Create Country</Typography>
                                <Typography variant="body2" color="text.secondary">
                                    Add a new market entry to the Global Market Expansion Dashboard.
                                </Typography>
                            </Box>

                            <TextField
                                label="Country Code"
                                value={form.code}
                                onChange={(e) => updateField("code", e.target.value)}
                                placeholder="US"
                            />

                            <TextField
                                label="Country Name"
                                value={form.name}
                                onChange={(e) => updateField("name", e.target.value)}
                                placeholder="United States"
                            />

                            <TextField
                                label="Region"
                                value={form.region}
                                onChange={(e) => updateField("region", e.target.value)}
                                placeholder="North America"
                            />

                            <TextField
                                label="Population"
                                type="number"
                                value={form.population}
                                onChange={(e) => updateField("population", Number(e.target.value))}
                            />

                            <TextField
                                label="GDP"
                                type="number"
                                value={form.gdp}
                                onChange={(e) => updateField("gdp", Number(e.target.value))}
                            />

                            <TextField
                                label="Readiness Score"
                                type="number"
                                value={form.readinessScore}
                                onChange={(e) => updateField("readinessScore", Number(e.target.value))}
                                slotProps={{
                                    htmlInput: { min: 0, max: 100 },
                                }}
                            />

                            <TextField
                                select
                                label="Risk Level"
                                value={form.riskLevel}
                                onChange={(e) => updateField("riskLevel", e.target.value)}
                            >
                                <MenuItem value="Low">Low</MenuItem>
                                <MenuItem value="Medium">Medium</MenuItem>
                                <MenuItem value="High">High</MenuItem>
                            </TextField>

                            <TextField
                                select
                                label="Status"
                                value={form.status}
                                onChange={(e) => updateField("status", e.target.value)}
                            >
                                <MenuItem value="Researching">Researching</MenuItem>
                                <MenuItem value="Shortlisted">Shortlisted</MenuItem>
                                <MenuItem value="Approved">Approved</MenuItem>
                                <MenuItem value="OnHold">OnHold</MenuItem>
                            </TextField>

                            <TextField
                                label="Notes"
                                value={form.notes}
                                onChange={(e) => updateField("notes", e.target.value)}
                                multiline
                                minRows={4}
                            />

                            <Button
                                variant="contained"
                                onClick={handleSubmit}
                                disabled={!isLoggedIn()}
                                title={!isLoggedIn() ? "Login required" : ""}
                            >
                                Create Country
                            </Button>

                            {success && (
                                <Typography variant="body2" color="success.main">
                                    {success}
                                </Typography>
                            )}

                            {error && (
                                <Typography variant="body2" color="error.main" sx={{ whiteSpace: "pre-wrap" }}>
                                    {error}
                                </Typography>
                            )}
                        </Stack>
                    </CardContent>
                </Card>
            </Container>
        </Box>
    );
}