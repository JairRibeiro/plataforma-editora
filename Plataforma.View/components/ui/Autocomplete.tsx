'use client';

import { useState, useEffect, useRef } from 'react';
import { LoadingSpinner } from './LoadingSpinner';

interface AutocompleteOption {
  id: number;
  nome: string;
  cpf?: string;
  escola?: string;
}

interface AutocompleteProps {
  onSelect: (option: AutocompleteOption) => void;
  onSearch: (termo: string) => Promise<AutocompleteOption[]>;
  onLoadInitial?: () => Promise<AutocompleteOption[]>;
  placeholder?: string;
  label?: string;
  minChars?: number;
  disabled?: boolean;
}

export function Autocomplete({
  onSelect,
  onSearch,
  onLoadInitial,
  placeholder = 'Digite para buscar...',
  label,
  minChars = 2,
  disabled = false,
}: AutocompleteProps) {
  const [inputValue, setInputValue] = useState('');
  const [options, setOptions] = useState<AutocompleteOption[]>([]);
  const [loading, setLoading] = useState(false);
  const [showDropdown, setShowDropdown] = useState(false);
  const [selectedIndex, setSelectedIndex] = useState(-1);
  const [initialLoad, setInitialLoad] = useState(false);
  const wrapperRef = useRef<HTMLDivElement>(null);
  const inputRef = useRef<HTMLInputElement>(null);
  const isSelectingRef = useRef(false);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (wrapperRef.current && !wrapperRef.current.contains(event.target as Node)) {
        setShowDropdown(false);
      }
    };

    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  useEffect(() => {
    // Se está selecionando, não faz busca
    if (isSelectingRef.current) {
      isSelectingRef.current = false;
      return;
    }

    const delayDebounce = setTimeout(async () => {
      if (inputValue.length >= minChars) {
        setLoading(true);
        try {
          const results = await onSearch(inputValue);
          setOptions(results);
          setShowDropdown(true);
          setSelectedIndex(-1);
        } catch (error) {
          console.error('Erro ao buscar:', error);
          setOptions([]);
        } finally {
          setLoading(false);
        }
      } else {
        setOptions([]);
        setShowDropdown(false);
      }
    }, 300);

    return () => clearTimeout(delayDebounce);
  }, [inputValue, minChars, onSearch]);

  const handleSelect = (option: AutocompleteOption) => {
    isSelectingRef.current = true;
    setInputValue(option.nome);
    setShowDropdown(false);
    onSelect(option);
  };

  const loadInitialOptions = async () => {
    if (!onLoadInitial) return;
    
    setLoading(true);
    try {
      const results = await onLoadInitial();
      setOptions(results);
      setShowDropdown(true);
      setInitialLoad(true);
    } catch (error) {
      console.error('Erro ao carregar lista inicial:', error);
      setOptions([]);
    } finally {
      setLoading(false);
    }
  };

  const handleFocus = () => {
    // Não faz nada - a lista só abre ao clicar
  };

  const handleClick = () => {
    // Se campo vazio, carrega lista inicial
    if (!inputValue && onLoadInitial) {
      if (options.length > 0 && initialLoad) {
        setShowDropdown(true);
      } else {
        loadInitialOptions();
      }
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (!showDropdown || options.length === 0) return;

    switch (e.key) {
      case 'ArrowDown':
        e.preventDefault();
        setSelectedIndex(prev => (prev < options.length - 1 ? prev + 1 : prev));
        break;
      case 'ArrowUp':
        e.preventDefault();
        setSelectedIndex(prev => (prev > 0 ? prev - 1 : -1));
        break;
      case 'Enter':
        e.preventDefault();
        if (selectedIndex >= 0 && selectedIndex < options.length) {
          handleSelect(options[selectedIndex]);
        }
        break;
      case 'Escape':
        setShowDropdown(false);
        break;
    }
  };

  return (
    <div className="relative" ref={wrapperRef}>
      {label && (
        <label 
          className="block text-sm font-medium text-gray-700 mb-1"
          htmlFor="autocomplete-input"
        >
          {label}
        </label>
      )}
      <div className="relative">
        <input
          id="autocomplete-input"
          ref={inputRef}
          type="text"
          value={inputValue}
          onChange={(e) => setInputValue(e.target.value)}
          onKeyDown={handleKeyDown}
          onFocus={handleFocus}
          onClick={handleClick}
          placeholder={placeholder}
          disabled={disabled}
          className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent disabled:bg-gray-100 disabled:cursor-not-allowed placeholder:text-gray-500 text-gray-900"
          autoComplete="off"
          role="combobox"
          aria-expanded={showDropdown}
          aria-controls="autocomplete-listbox"
          aria-autocomplete="list"
          aria-activedescendant={selectedIndex >= 0 ? `autocomplete-option-${selectedIndex}` : undefined}
        />
        {loading && (
          <div className="absolute right-3 top-1/2 transform -translate-y-1/2" aria-label="Carregando">
            <LoadingSpinner size="small" />
          </div>
        )}
      </div>

      {showDropdown && options.length > 0 && (
        <div 
          id="autocomplete-listbox"
          role="listbox"
          className="absolute z-50 w-full mt-1 bg-white border border-gray-300 rounded-lg shadow-lg max-h-60 overflow-y-auto overflow-x-hidden"
        >
          {options.map((option, index) => (
            <button
              key={option.id}
              id={`autocomplete-option-${index}`}
              role="option"
              aria-selected={index === selectedIndex}
              onClick={() => handleSelect(option)}
              className={`w-full px-4 py-3 text-left hover:bg-blue-50 hover:shadow-sm focus:bg-blue-50 focus:outline-none border-b border-gray-100 last:border-b-0 transition-all duration-150 cursor-pointer ${
                index === selectedIndex ? 'bg-blue-50 shadow-sm' : ''
              }`}
            >
              <div className="font-medium text-gray-900 break-words">{option.nome}</div>
              <div className="text-sm text-gray-600 mt-1 space-y-0.5">
                {option.cpf && <div className="break-words">CPF: {option.cpf}</div>}
                {option.escola && <div className="break-words">Escola: {option.escola}</div>}
              </div>
            </button>
          ))}
        </div>
      )}

      {showDropdown && !loading && inputValue.length >= minChars && options.length === 0 && (
        <div 
          className="absolute z-50 w-full mt-1 bg-white border border-gray-300 rounded-lg shadow-lg p-4 text-center text-gray-500"
          role="status"
        >
          Nenhum aluno encontrado
        </div>
      )}

      {!showDropdown && inputValue.length > 0 && inputValue.length < minChars && (
        <div className="mt-1 text-sm text-gray-500" role="status">
          Digite pelo menos {minChars} caracteres para refinar a busca
        </div>
      )}
    </div>
  );
}
