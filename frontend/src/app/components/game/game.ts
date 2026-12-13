import { Component, computed, inject, OnInit, signal } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { BoardComponent } from "../board/board";
import { GameService } from "../../services/GameService";
import { NzModalModule } from "ng-zorro-antd/modal";

@Component({
    selector: "chass-game",
    templateUrl: "./game.html",
    imports: [BoardComponent, NzModalModule]
})
export class GameComponent implements OnInit {
    private hub = inject(GameService);
    private router = inject(Router);

    gameId = inject(ActivatedRoute).snapshot.paramMap.get("id")!;
    board = this.hub.board;

    dismissed = signal(false);
    over = computed(() => this.board()?.gameResult ?? null);

    resultText = computed(() => {
        const o = this.over();
        if (!o)
            return "";

        if (!o.winner)
            return `Draw (${o.reason})`;

        return o.winner === this.board()?.yourColor ?
            `You won (${o.reason})` : `You lost (${o.reason})`;
    });

    async ngOnInit() {
        const board = await this.hub.enterGame(this.gameId);

        if (!board)
            this.router.navigate(["/"]);
    }

    onMove(m: { from: string; to: string }) {
        this.hub.makeMove(this.gameId, m.from, m.to);
    }

    leave() {
        this.router.navigate([ "/" ])
    }
}
