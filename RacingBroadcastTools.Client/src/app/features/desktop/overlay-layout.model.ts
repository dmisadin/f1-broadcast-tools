export interface WidgetPlacement {
    key: string;
    displayName: string;
    baseWidth: number;
    baseHeight: number;
    width: number;
    height: number;
    x: number;
    y: number;
    scale: number;
    isVisible: boolean;
}

export interface OverlayLayout {
    stageWidth: number;
    stageHeight: number;
    scaleMin: number;
    scaleMax: number;
    scaleStep: number;
    scaleDefault: number;
    isEditing: boolean;
    anyVisible: boolean;
    widgets: WidgetPlacement[];
}
