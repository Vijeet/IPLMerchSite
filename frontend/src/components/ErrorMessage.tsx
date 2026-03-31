interface ErrorMessageProps { 
  message: string; 
}
const ErrorMessage = ({ message }: ErrorMessageProps) => <div className="error">{message}</div>;
export default ErrorMessage;
