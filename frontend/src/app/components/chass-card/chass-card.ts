import { Component, input } from "@angular/core";

@Component({
    selector: "chass-card",
    templateUrl: "./chass-card.html"
})
export class ChassCardComponent {
    title = input<string>("");
};
