#!/usr/bin/env bash
# wait-for-it.sh

set -e

hostport="$1"
shift

timeout=15
while [ "$1" != "" ]; do
  case $1 in
    --timeout)
      timeout="$2"
      shift
      ;;
    --)
      shift
      break
      ;;
    *)
      break
      ;;
  esac
  shift
done

cmd="$@"

host=$(echo $hostport | cut -d: -f1)
port=$(echo $hostport | cut -d: -f2)

start_time=$(date +%s)

until nc -z "$host" "$port"; do
  current_time=$(date +%s)
  elapsed_time=$((current_time - start_time))
  if [ $elapsed_time -ge $timeout ]; then
    >&2 echo "Timeout after $timeout seconds waiting for $hostport"
    exit 1
  fi
  >&2 echo "$hostport is unavailable - sleeping"
  sleep 1
done

>&2 echo "$hostport is up - executing command"
if [ -n "$cmd" ]; then
  exec $cmd
fi

