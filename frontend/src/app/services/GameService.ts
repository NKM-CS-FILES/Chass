import { inject, Injectable, signal } from "@angular/core";
import { Router } from "@angular/router";
import * as signalr from "@microsoft/signalr"

@Injectable({ providedIn: "root" })
export class GameService {
    private router = inject(Router);

    private conn = new signalr.HubConnectionBuilder()
        .withUrl("http://localhost:5000/hub/game", {
            accessTokenFactory: () => localStorage.getItem("authorization") ?? ""
        })
        .withAutomaticReconnect()
        .build();

    private starting?: Promise<void>;

    board = signal<any | null>(null);

    constructor() {
        this.conn.on("GameStarted", (gameId: string) => this.router.navigate(["/game", gameId]));
        this.conn.on("Board", b => this.board.set(b));
        this.conn.on("Error", msg => console.error(msg));
    }

    private ensureStarted(): Promise<void> {
        if (this.conn.state === signalr.HubConnectionState.Connected)
            return Promise.resolve();

        this.starting ??= this.conn.start().finally(() => (this.starting = undefined));
        return this.starting;
    }

    async createGame(): Promise<string> {
        await this.ensureStarted();
        return this.conn.invoke<string>("CreateGame");
    }

    async join(code: string): Promise<boolean> {
        await this.ensureStarted();
        return this.conn.invoke<boolean>("JoinByCode", code);
    }

    async cancelGame() {
        await this.ensureStarted();
        await this.conn.invoke("CancelGame");
    }

    async enterGame(id: string) {

        await this.ensureStarted();
        const board = await this.conn.invoke("EnterGame", id);
        console.log("board", JSON.stringify(board));
        this.board.set(board);
        return board;
    }

    async makeMove(id: string, from: string, to: string) {
        await this.ensureStarted();
        await this.conn.invoke("MakeMove", id, from, to);
    }
};
