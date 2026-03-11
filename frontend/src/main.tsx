import React from 'react'
import ReactDOM from 'react-dom/client'

import App from './App'
import CreateCountryPage from "./pages/CreateCountryPage";

import { CssBaseline, ThemeProvider, createTheme } from "@mui/material";
import { BrowserRouter, Route, Routes } from "react-router-dom";
import ReportsPage from "./pages/ReportsPage";

const theme = createTheme({
    palette: {
        mode: "light",
    },
});

ReactDOM.createRoot(document.getElementById('root')!).render(
    <React.StrictMode>
        <ThemeProvider theme={theme}>
            <CssBaseline />
            <BrowserRouter>
                <Routes>
                    <Route path="/" element={<App />} />
                    <Route path="/create" element={<CreateCountryPage />} />
                    <Route path="/reports" element={<ReportsPage />} />
                </Routes>
            </BrowserRouter>
        </ThemeProvider>
    </React.StrictMode>
)