
export type Color = "w" | "b";

export interface Square {
    name:  string;
    piece: string | null;
    light: boolean;
};

export interface ParsedFen {
    squares:  Square[];
    turn:     Color;

    castling: {
        wK: boolean;
        wQ: boolean;
        bK: boolean;
        bQ: boolean
    };

    enPassant: string | null;

    halfMoveClock: number;
    fullMoveClock: number;
}

const FILES = 'abcdefgh';

export function parseFen(fen: string): ParsedFen | undefined {
    const [
        placement,
        turn     = "w",
        castling = "-",
        ep       = "-",
        half     = "0",
        full     = "1"
    ] = fen.trim().split(/\s+/);

    const rows = placement.split("/");

    if (rows.length !== 8)
        return undefined;

    const squares: Square[] = [];

    rows.forEach((row, rank) => {
        let file = 0;

        for (const ch of row) {
            if (/[1-8]/.test(ch)) {
                for (let i = 0; i < parseInt(ch, 10); ++i) {
                    squares.push({
                        name: FILES[file] + (8 - rank),
                        piece: null,
                        light: ((rank + file) % 2) === 0
                    })

                    ++file;
                }
            }
            else if (/[prnbqkPRNBQK]/.test(ch)) {
                squares.push({
                    name: FILES[file] + (8 - rank),
                    piece: ch,
                    light: ((rank + file) % 2) === 0
                })

                ++file;
            }
            else {
                return undefined;
            }
        }

        if (file !== 8)
            return undefined;
    });

    return {
        squares,
        turn: turn === "b" ? "b" : "w",
        castling: {
            wK: castling.includes("K"),
            wQ: castling.includes("Q"),
            bK: castling.includes("k"),
            bQ: castling.includes("q"),
        },
        enPassant: ep === "-" ? null : ep,
        halfMoveClock: parseInt(half, 10),
        fullMoveClock: parseInt(full, 10)
    };
}
