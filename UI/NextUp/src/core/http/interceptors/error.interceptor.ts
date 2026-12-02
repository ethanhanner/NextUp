import { HttpInterceptorFn } from "@angular/common/http";
import { catchError, throwError } from "rxjs";

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
    return next(req).pipe(
        catchError((error) => {
            switch (error.status) {
                case 401:
                    // redirect to login
                    break;
                
                case 403:
                    // show forbidden error
                    break;
                
                case 500:
                    // show generic server error
                    break;
            }

            return throwError(() => error);
        })
    );
};