export interface ValidationProblemDetails {
    title?: string;
    status?: number;
    errors?: Record<string, string[]>;
}