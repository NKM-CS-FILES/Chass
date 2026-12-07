import { Component } from "@angular/core";
import { ChassCardComponent } from "../chass-card/chass-card";
import { NzButtonComponent } from "ng-zorro-antd/button";
import { NzSelectModule } from 'ng-zorro-antd/select';
import { FormsModule } from "@angular/forms";
import { NzIconModule } from "ng-zorro-antd/icon";
import { NzTooltipModule } from 'ng-zorro-antd/tooltip';

@Component({
    selector: "chass-play-card",
    templateUrl: "./play-card.html",
    imports: [
        ChassCardComponent,
        NzButtonComponent,
        FormsModule,
        NzSelectModule,
        NzIconModule,
        NzTooltipModule
    ]
})
export class PlayCardComponent {

};
