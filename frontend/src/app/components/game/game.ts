import { Component, inject, OnInit } from "@angular/core";
import { ActivatedRoute, Router } from "@angular/router";
import { BoardComponent } from "../board/board";
import { GameService } from "../../services/GameService";

@Component({
    selector: "chass-game",
    templateUrl: "./game.html",
    imports: [BoardComponent]
})
export class GameComponent implements OnInit {
    private hub    = inject(GameService);
    private router = inject(Router);

    gameId = inject(ActivatedRoute).snapshot.paramMap.get("id")!;
    board  = this.hub.board;

    async ngOnInit() {
        const board = await this.hub.enterGame(this.gameId);

        if (!board)
            this.router.navigate(["/"]);
    }

    onMove(m: { from: string; to: string }) {
        this.hub.makeMove(this.gameId, m.from, m.to);
    }
}
