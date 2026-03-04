import React, { useMemo } from "react";
import WorldSvg from "../assets/world-map.svg?react";

type Props = {
    selectedCode?: string;
    onSelectCode: (code: string) => void;
};

export default function WorldMap({ selectedCode, onSelectCode }: Props) {
    const selected = useMemo(
        () => (selectedCode ?? "").trim().toUpperCase(),
        [selectedCode]
    );

    function handleClick(e: React.MouseEvent<SVGSVGElement>) {
        const target = e.target as Element | null;
        if (!target) return;

        // handles <g> wrappers and finds element with an id
        const withId = target.closest("[id]");
        if (!withId) return;

        const code = withId.getAttribute("id")?.trim().toUpperCase();
        if (!code) return;

        // guards against non-standard/wierd country codes
        if (code.length < 2 || code.length > 3) return;

        onSelectCode(code);
    }

    return (
        <div style={{ border: "1px solid #ddd", borderRadius: 8, padding: 8 }}>
            <WorldSvg onClick={handleClick} style={{ width: "100%", height: "auto" }} />

            {/* should highlight the selected country by ID */}
            <style>
                {selected
                    ? `
            svg [id="${selected}"] {
              stroke: #111;
              stroke-width: 1.2px;
              filter: brightness(0.85);
            }
          `
                    : ""}
            </style>
        </div>
    );
}
