import { Injectable, signal } from "@angular/core";
import * as signalr from "@microsoft/signalr"

@Injectable({ providedIn: "root" })
export class GameService {
    private conn = new signalr.HubConnectionBuilder()
        .withUrl("http://localhost:5000/hub/game")
        .withAutomaticReconnect()
        .build();

    board = signal<any | null>(null);

    private async ensureStarted() {
        if (this.conn.state === signalr.HubConnectionState.Disconnected)
            await this.conn.start();
    }

    constructor() {
        this.conn.on("Board", b => this.board.set(b));
        this.conn.on("Error", msg => console.error(msg));
    }

    async join(code: string) {
        if (this.conn.state === signalr.HubConnectionState.Disconnected)
            await this.conn.start();

        await this.conn.invoke("JoinGame", code);
    }

    async createGame(side: string): Promise<string> {
        await this.ensureStarted();
        return this.conn.invoke<string>("CreateGame", side);
    }
};
