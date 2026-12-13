import { Component, computed, inject, signal } from "@angular/core";
import { ChassCardComponent } from "../chass-card/chass-card";
import { NzRadioModule } from "ng-zorro-antd/radio";
import { FormsModule } from "@angular/forms";
import { NzSegmentedModule } from 'ng-zorro-antd/segmented';
import { NzMessageService } from "ng-zorro-antd/message";
import { NzSpinModule } from "ng-zorro-antd/spin";
import { NzTooltipDirective } from "ng-zorro-antd/tooltip";
import { NzIconModule } from "ng-zorro-antd/icon";
import { NzButtonModule } from "ng-zorro-antd/button";
import { GameService } from "../../services/GameService";
import { Router } from "@angular/router";

@Component({
    selector: "chass-game-setup",
    templateUrl: "./game-setup.html",
    imports: [
        FormsModule,
        ChassCardComponent,
        NzRadioModule,
        NzSegmentedModule,
        NzTooltipDirective,
        NzSpinModule,
        NzIconModule,
        NzButtonModule
    ]
})
export class GameSetupComponent {
    private message = inject(NzMessageService);
    private hub = inject(GameService);
    private router = inject(Router);

    side = signal<string>("Random");
    code = signal<string>("");

    codeStr = computed(() => {

        return String(this.code()).padStart(8, "0");
    })

    async ngOnInit() {
        try {
            this.code.set(await this.hub.createGame());
        } catch {
            this.message.error("Couldn't create a game");
        }
    }

    ngOnDestroy() {
        this.hub.cancelGame();
    }

    copyCode() {
        navigator.clipboard.writeText(this.codeStr());
        this.message.success("Code copied");
    }

    cancel() {
        this.router.navigate(["/"]);
    }
};
