import { useState } from "react";
import {
    Box, Button, Card,
    CardContent, Container,
    Stack, TextField, Typography
} from "@mui/material";
import { useNavigate } from "react-router-dom";
import { login } from "../api/auth";
import { saveToken } from "../auth/token";

export default function LoginPage() {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    async function handleLogin() {
        try {
            const result = await login({ username, password });
            saveToken(result.token);
            setError("");
            navigate("/");
        } catch (err) {
            setError(String(err));
        }
    }

    return (
        <Box sx={{ minHeight: "100vh", bgcolor: "background.default", py: 4 }}>
            <Container maxWidth="sm">
                <Card variant="outlined">
                    <CardContent>
                        <Stack spacing={2}>
                            <Typography variant="h5">Login</Typography>
                            <Typography variant="body2" color="text.secondary">
                                Sign in to access protected create, update, and delete actions.
                            </Typography>

                            <TextField
                                label="Username"
                                value={username}
                                onChange={(e) => setUsername(e.target.value)}
                            />

                            <TextField
                                label="Password"
                                type="password"
                                value={password}
                                onChange={(e) => setPassword(e.target.value)}
                                onKeyDown={(e) => {
                                    if (e.key === "Enter") handleLogin();
                                }}
                            />

                            <Button variant="contained" onClick={handleLogin}>
                                Log In
                            </Button>

                            {error && (
                                <Typography color="error" sx={{ whiteSpace: "pre-wrap" }}>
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
