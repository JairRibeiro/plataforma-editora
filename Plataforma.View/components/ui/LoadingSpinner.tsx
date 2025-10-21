interface LoadingSpinnerProps {
  size?: 'small' | 'medium' | 'large';
}

export function LoadingSpinner({ size = 'medium' }: LoadingSpinnerProps) {
  const sizeClasses = {
    small: 'h-4 w-4',
    medium: 'h-12 w-12',
    large: 'h-16 w-16',
  };

  const containerClasses = {
    small: 'py-0',
    medium: 'py-12',
    large: 'py-16',
  };

  return (
    <div className={`flex justify-center items-center ${containerClasses[size]}`}>
      <div className={`animate-spin rounded-full ${sizeClasses[size]} border-b-2 border-blue-600`}></div>
    </div>
  );
}
