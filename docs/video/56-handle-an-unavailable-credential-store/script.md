# 56 · Handle an unavailable credential store

## A locked store
A feature needs a saved credential.
The computer cannot open its secure store.

## Read the reason
Look for the feature that stopped.
Check whether the credential store is available.

## Protect the secret
The error should explain what failed.
Keep the secret itself out of support messages.

## Restore access
Restore access to the computer’s credential store.
Retry the affected feature.

## Check the outcome
Check that the feature works again.
