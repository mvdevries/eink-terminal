import eslint from '@eslint/js';
import tseslint from 'typescript-eslint';
import angular from 'angular-eslint';
import boundaries from 'eslint-plugin-boundaries';
import { importX } from 'eslint-plugin-import-x';

const unsafeHtmlSyntax = [
  {
    selector: 'MemberExpression[property.name=/^(innerHTML|outerHTML)$/]',
    message: 'Do not use innerHTML or outerHTML. Show untrusted text as text.',
  },
  {
    selector: "CallExpression[callee.property.name='insertAdjacentHTML']",
    message: 'Do not use insertAdjacentHTML.',
  },
  {
    selector: "CallExpression[callee.object.name='document'][callee.property.name=/^(write|writeln)$/]",
    message: 'Do not use document.write.',
  },
  {
    selector: 'MemberExpression[property.name=/^bypassSecurityTrust/]',
    message: 'Do not bypass the Angular sanitizer.',
  },
  {
    selector:
      "CallExpression[callee.property.name='createElement'][arguments.0.value=/^(script|iframe|object|embed)$/i]",
    message: 'Do not create script, iframe, object or embed elements.',
  },
  {
    selector: "CallExpression[callee.object.name='window'][callee.property.name='open']",
    message: 'Do not use window.open.',
  },
];

const browserGlobals = [
  'window',
  'document',
  'navigator',
  'location',
  'history',
  'localStorage',
  'sessionStorage',
  'indexedDB',
  'fetch',
  'XMLHttpRequest',
  'setTimeout',
  'setInterval',
  'clearTimeout',
  'clearInterval',
  'requestAnimationFrame',
  'performance',
  'crypto',
].map((name) => ({ name, message: `Do not use the browser global ${name} in this layer.` }));

export default tseslint.config(
  {
    ignores: [
      'dist/**',
      'coverage/**',
      'out-tsc/**',
      'node_modules/**',
      '.angular/**',
      'playwright-report/**',
      'test-results/**',
      'blob-report/**',
      'e2e/.features-gen/**',
      '.features-gen/**',
      'src/infrastructure/mgmt-api/generated/**',
    ],
  },
  {
    files: ['**/*.mjs', '**/*.js'],
    extends: [eslint.configs.recommended],
    languageOptions: {
      globals: {
        process: 'readonly',
        console: 'readonly',
        URL: 'readonly',
        fetch: 'readonly',
        setTimeout: 'readonly',
        clearTimeout: 'readonly',
      },
    },
  },
  {
    files: ['**/*.ts'],
    extends: [
      eslint.configs.recommended,
      ...tseslint.configs.strictTypeChecked,
      ...tseslint.configs.stylisticTypeChecked,
      ...angular.configs.tsRecommended,
    ],
    languageOptions: {
      parserOptions: {
        projectService: true,
        tsconfigRootDir: import.meta.dirname,
      },
    },
    processor: angular.processInlineTemplates,
    plugins: {
      'import-x': importX,
    },
    settings: {
      'import-x/resolver': { node: { extensions: ['.ts', '.mjs', '.js', '.json'] } },
      'import-x/parsers': { '@typescript-eslint/parser': ['.ts'] },
      'import-x/extensions': ['.ts', '.js', '.mjs'],
    },
    rules: {
      '@angular-eslint/directive-selector': [
        'error',
        { type: 'attribute', prefix: 'eink', style: 'camelCase' },
      ],
      '@angular-eslint/component-selector': [
        'error',
        { type: 'element', prefix: 'eink', style: 'kebab-case' },
      ],
      '@angular-eslint/prefer-on-push-component-change-detection': 'error',
      '@angular-eslint/component-max-inline-declarations': ['error', { template: 0, styles: 0 }],
      '@angular-eslint/prefer-signals': 'error',
      '@angular-eslint/no-explicit-any': 'off',
      '@typescript-eslint/no-explicit-any': 'error',
      '@typescript-eslint/dot-notation': [
        'error',
        { allowProtectedClassPropertyAccess: true, allowPrivateClassPropertyAccess: true },
      ],
      '@typescript-eslint/consistent-type-definitions': ['error', 'interface'],
      '@typescript-eslint/no-extraneous-class': ['error', { allowWithDecorator: true }],
      '@typescript-eslint/restrict-template-expressions': ['error', { allowNumber: true }],
      'import-x/no-cycle': 'error',
      'no-console': ['error', { allow: ['warn', 'error'] }],
      'no-eval': 'error',
      'no-implied-eval': 'off',
      '@typescript-eslint/no-implied-eval': 'error',
      'no-new-func': 'error',
      'no-restricted-syntax': ['error', ...unsafeHtmlSyntax],
    },
  },
  {
    files: ['src/**/*.ts'],
    plugins: { boundaries },
    settings: {
      'boundaries/include': ['src/**/*.ts'],
      'import/resolver': { node: { extensions: ['.ts', '.js', '.mjs'] } },
      'boundaries/elements': [
        { type: 'domain', pattern: 'src/domain' },
        { type: 'application', pattern: 'src/application' },
        { type: 'infrastructure', pattern: 'src/infrastructure' },
        { type: 'presentation', pattern: 'src/presentation' },
        { type: 'testing', pattern: 'src/testing' },
        { type: 'composition-root', pattern: 'src' },
      ],
      'boundaries/files': [{ pattern: '**/*.spec.ts', category: 'test' }],
    },
    rules: {
      'boundaries/dependencies': [
        'error',
        {
          default: 'disallow',
          policies: [
            { from: { element: { type: 'domain' } }, allow: { to: { element: { types: ['domain'] } } } },
            {
              from: { element: { type: 'application' } },
              allow: { to: { element: { types: ['domain', 'application'] } } },
            },
            {
              from: { element: { type: 'infrastructure' } },
              allow: { to: { element: { types: ['domain', 'application', 'infrastructure'] } } },
            },
            {
              from: { element: { type: 'presentation' } },
              allow: { to: { element: { types: ['domain', 'application', 'presentation'] } } },
            },
            {
              from: { element: { type: 'testing' } },
              allow: { to: { element: { types: ['domain', 'application', 'testing'] } } },
            },
            {
              from: { element: { type: 'composition-root' } },
              allow: {
                to: {
                  element: {
                    types: ['domain', 'application', 'infrastructure', 'presentation', 'composition-root'],
                  },
                },
              },
            },
            {
              from: { file: { categories: 'test' } },
              allow: { to: { element: { types: ['testing', 'composition-root'] } } },
            },
          ],
        },
      ],
    },
  },
  {
    files: ['src/domain/**/*.ts'],
    rules: {
      'no-restricted-imports': [
        'error',
        {
          patterns: [
            {
              group: ['@angular/*', 'rxjs', 'rxjs/*', '@jsverse/*'],
              message: 'The domain uses no frameworks or libraries.',
            },
          ],
        },
      ],
      'no-restricted-globals': ['error', ...browserGlobals],
    },
  },
  {
    files: ['src/application/**/*.ts'],
    ignores: ['src/application/**/*.spec.ts'],
    rules: {
      'no-restricted-imports': [
        'error',
        {
          patterns: [
            {
              group: ['@angular/*', '!@angular/core', 'rxjs', 'rxjs/*', '@jsverse/*'],
              message: 'The application layer only uses Angular dependency injection and signals.',
            },
          ],
        },
      ],
      'no-restricted-globals': ['error', ...browserGlobals],
    },
  },
  {
    files: ['src/presentation/**/*.ts'],
    rules: {
      'no-restricted-imports': [
        'error',
        {
          patterns: [
            {
              group: ['@angular/common/http', '@angular/common/http/*'],
              message: 'The management API is reached through the application layer, not over HTTP here.',
            },
          ],
        },
      ],
    },
  },
  {
    files: ['**/*.spec.ts', 'src/testing/**/*.ts'],
    rules: {
      '@typescript-eslint/no-non-null-assertion': 'off',
      '@angular-eslint/component-max-inline-declarations': 'off',
      '@typescript-eslint/prefer-promise-reject-errors': ['error', { allowThrowingUnknown: true }],
    },
  },
  {
    files: ['e2e/**/*.ts', 'playwright.config.ts'],
    rules: {
      'no-console': 'off',
      'no-empty-pattern': ['error', { allowObjectPatternsAsParameters: true }],
    },
  },
  {
    files: ['**/*.html'],
    extends: [...angular.configs.templateRecommended, ...angular.configs.templateAccessibility],
    rules: {
      '@angular-eslint/template/prefer-control-flow': 'error',
      '@angular-eslint/template/prefer-self-closing-tags': 'error',
      'no-restricted-syntax': [
        'error',
        {
          selector: 'BoundAttribute[name=/^(innerHTML|outerHTML|srcdoc)$/]',
          message: 'Do not bind innerHTML, outerHTML or srcdoc. Show untrusted text as text.',
        },
        {
          selector: 'BoundAttribute[name=/^(href|src|srcset|xlink:href|action|formaction|poster|data)$/]',
          message: 'Do not bind data to a link or source. Only fixed links and router links are allowed.',
        },
        {
          selector:
            "Element:has(> TextAttribute[name='target'][value='_blank']):not(:has(> TextAttribute[name='rel'][value=/noopener/][value=/noreferrer/]))",
          message: 'A link with target="_blank" needs rel="noopener noreferrer".',
        },
      ],
    },
  },
);
