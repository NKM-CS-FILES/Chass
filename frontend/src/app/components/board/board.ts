import { Component, computed, effect, HostListener, input, output, signal } from "@angular/core";
import { parseFen, Square } from "../../lib/fen";

interface PieceDrag {
    from: string;
    src: string;
    x: number;
    y: number;
    size: number;
};

@Component({
    selector: "chass-board",
    templateUrl: "./board.html",
    styles: [":host { display: block; }"]
})
export class BoardComponent {

    fen = input("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");
    flipped = input(false);
    darkSqrColor = input("#5f6b7a");
    lightSqrColor = input("#c8ccd4");
    pieceTheme = input("outline");

    move = output<{ from: string; to: string }>();

    parsed = computed(() => parseFen(this.fen()));

    squares = computed<Square[]>(() => {
        const sqrs = this.parsed()!.squares;
        return this.flipped() ? [...sqrs].reverse() : sqrs;
    });

    dragging = signal<PieceDrag | null>(null);

    legalMoves = input<Record<string, string[]>>({});
    selected = signal<string | null>(null);

    targets = computed(() => {
        const from = this.selected();
        return new Set(from ? this.legalMoves()[from] ?? [] : []);
    });

    constructor() {
        effect(() => { this.fen(); this.selected.set(null); });
    }

    pieceImage(piece: string | null): string | null {
        if (!piece)
            return null;

        const color = piece === piece.toUpperCase() ? "w" : "b";

        return `/pieces/${this.pieceTheme()}/${color}${piece.toUpperCase()}.svg`;
    }

    pieceDown(evt: PointerEvent, sqr: Square) {
        const sel = this.selected();

        if (sel && this.targets().has(sqr.name)) {
            this.move.emit({ from: sel, to: sqr.name });
            this.selected.set(null);
            return;
        }

        const src = this.pieceImage(sqr.piece);

        if (!src || !this.legalMoves()[sqr.name]) {
            this.selected.set(null);
            return;
        }

        evt.preventDefault();
        this.selected.set(sqr.name);

        const size = (evt.currentTarget as HTMLElement).getBoundingClientRect().width;
        this.dragging.set({ from: sqr.name, src, x: evt.clientX, y: evt.clientY, size });
    }

    @HostListener("document:pointermove", ["$event"])
    pieceMoveDrag(e: PointerEvent) {
        const pieceDrag = this.dragging();

        if (pieceDrag)
            this.dragging.set({
                ...pieceDrag,
                x: e.clientX,
                y: e.clientY
            });
    }

    @HostListener("document:pointerup", ["$event"])
    pieceUp(e: PointerEvent) {
        const pieceDrag = this.dragging();

        if (!pieceDrag)
            return;

        this.dragging.set(null);

        const to = document.elementFromPoint(e.clientX, e.clientY)
            ?.closest("[data-square]")
            ?.getAttribute("data-square");

        if (to && to !== pieceDrag.from && this.targets().has(to)) {
            this.move.emit({ from: pieceDrag.from, to });
            this.selected.set(null);
        } else if (to !== pieceDrag.from) {
            this.selected.set(null);
        }
    }
}
